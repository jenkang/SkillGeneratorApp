using System;
using System.IO;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace SkillGeneratorApp
{
    public partial class MainForm : Form
    {
        // 控制項欄位宣告於 MainForm.Designer.cs；此處只放執行期狀態。
        private string _loadedImageBase64;
        private string _loadedImageMediaType;
        private string _bootstrapImageBase64;
        private string _bootstrapImageMediaType;
        private string _lastHandoff;

        public MainForm()
        {
            InitializeComponent();

            // 以下為執行期才能決定的值，設計工具不會序列化，故不放在 InitializeComponent。
            // Key 由使用者層級環境變數 ANTHROPIC_API_KEY 帶入，不寫死在原始碼避免隨程式碼外流
            txtApiKey.Text = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY") ?? "";
            cmbModel.SelectedIndex = 0;
        }

        #region 事件處理：需求1 程式碼反轉

        private void BtnLoadCodeFile_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "選擇要分析的程式碼檔案",
                Filter = "程式碼檔案 (*.cs;*.py;*.js;*.ts;*.java;*.cpp;*.c;*.go;*.rb;*.php)|*.cs;*.py;*.js;*.ts;*.java;*.cpp;*.c;*.go;*.rb;*.php|所有檔案 (*.*)|*.*",
                Multiselect = true
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                var sb = new StringBuilder(txtCodeInput.Text);
                foreach (var path in dlg.FileNames)
                {
                    if (sb.Length > 0) sb.AppendLine().AppendLine();
                    sb.AppendLine($"// ===== 檔案：{Path.GetFileName(path)} =====");
                    sb.AppendLine(File.ReadAllText(path));
                }
                txtCodeInput.Text = sb.ToString();
            }
        }

        private void BtnSaveCodeSkill_Click(object sender, EventArgs e)
        {
            SaveMarkdown(txtCodeOutput.Text);
        }

        private async void BtnGenerateFromCode_Click(object sender, EventArgs e)
        {
            if (!ValidateApiSettings()) return;

            if (string.IsNullOrWhiteSpace(txtCodeInput.Text))
            {
                MessageBox.Show(this, "請先貼上程式碼，或選擇程式碼檔案載入。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string userPrompt =
                "以下是需要分析的程式碼內容，請依照系統指示反向產生對應的 SKILL.md：\n\n" +
                "```\n" + txtCodeInput.Text + "\n```";

            await RunGenerationAsync(
                systemPrompt: SkillPrompts.CodeReverseSystemPrompt,
                userText: userPrompt,
                image: null,
                outputBox: txtCodeOutput,
                generateButton: btnGenerateFromCode,
                saveButton: btnSaveCodeSkill,
                statusLabel: lblCodeStatus);
        }

        #endregion

        #region 事件處理：需求2 文字／圖片需求轉換

        private void BtnLoadImage_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "選擇需求相關圖片（流程圖／截圖／手寫需求單等）",
                Filter = "圖片檔案 (*.png;*.jpg;*.jpeg;*.gif;*.webp)|*.png;*.jpg;*.jpeg;*.gif;*.webp"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    byte[] bytes = File.ReadAllBytes(dlg.FileName);
                    _loadedImageBase64 = Convert.ToBase64String(bytes);
                    _loadedImageMediaType = GetImageMediaType(dlg.FileName);

                    picPreview.Image?.Dispose();
                    picPreview.Image = Image.FromFile(dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "圖片載入失敗：" + ex.Message, "錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ClearLoadedImage();
                }
            }
        }

        private void BtnClearImage_Click(object sender, EventArgs e)
        {
            ClearLoadedImage();
        }

        private void BtnSaveRequirementSkill_Click(object sender, EventArgs e)
        {
            SaveMarkdown(txtRequirementOutput.Text);
        }

        private void ClearLoadedImage()
        {
            _loadedImageBase64 = null;
            _loadedImageMediaType = null;
            picPreview.Image?.Dispose();
            picPreview.Image = null;
        }

        private static string GetImageMediaType(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            switch (ext)
            {
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".webp": return "image/webp";
                default: return "image/png";
            }
        }

        private async void BtnGenerateFromRequirement_Click(object sender, EventArgs e)
        {
            if (!ValidateApiSettings()) return;

            if (string.IsNullOrWhiteSpace(txtRequirementText.Text) && _loadedImageBase64 == null)
            {
                MessageBox.Show(this, "請輸入需求文字，或載入一張需求相關圖片（至少擇一）。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string userPrompt = string.IsNullOrWhiteSpace(txtRequirementText.Text)
                ? "請根據附上的圖片內容，依照系統指示產生對應的 SKILL.md。"
                : "以下是需求說明文字，請依照系統指示產生對應的 SKILL.md" +
                  (_loadedImageBase64 != null ? "（並請一併參考附上的圖片內容）" : "") +
                  "：\n\n" + txtRequirementText.Text;

            ImageAttachment image = _loadedImageBase64 != null
                ? new ImageAttachment { Base64Data = _loadedImageBase64, MediaType = _loadedImageMediaType }
                : null;

            await RunGenerationAsync(
                systemPrompt: SkillPrompts.RequirementToSkillSystemPrompt,
                userText: userPrompt,
                image: image,
                outputBox: txtRequirementOutput,
                generateButton: btnGenerateFromRequirement,
                saveButton: btnSaveRequirementSkill,
                statusLabel: lblRequirementStatus);
        }

        #endregion

        #region 需求3：新專案啟動（Spec Kit）

        private void BtnBrowseParentDir_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog { Description = "選擇新專案要建立在哪個資料夾底下" })
            {
                if (Directory.Exists(txtParentDir.Text)) dlg.SelectedPath = txtParentDir.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK) txtParentDir.Text = dlg.SelectedPath;
            }
        }

        private void BtnLoadBootstrapImage_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "選擇需求相關圖片（流程圖／截圖／手寫需求單等）",
                Filter = "圖片檔案 (*.png;*.jpg;*.jpeg;*.gif;*.webp)|*.png;*.jpg;*.jpeg;*.gif;*.webp"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    byte[] bytes = File.ReadAllBytes(dlg.FileName);
                    _bootstrapImageBase64 = Convert.ToBase64String(bytes);
                    _bootstrapImageMediaType = GetImageMediaType(dlg.FileName);

                    picBootstrapPreview.Image?.Dispose();
                    picBootstrapPreview.Image = Image.FromFile(dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "圖片載入失敗：" + ex.Message, "錯誤",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ClearBootstrapImage();
                }
            }
        }

        private void BtnClearBootstrapImage_Click(object sender, EventArgs e)
        {
            ClearBootstrapImage();
        }

        private void BtnCopyHandoff_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(_lastHandoff);
            lblBootstrapStatus.Text = "已複製交付指令到剪貼簿";
        }

        private void ClearBootstrapImage()
        {
            _bootstrapImageBase64 = null;
            _bootstrapImageMediaType = null;
            picBootstrapPreview.Image?.Dispose();
            picBootstrapPreview.Image = null;
        }

        private async void BtnCheckEnvironment_Click(object sender, EventArgs e)
        {
            lblBootstrapStatus.Text = "檢查環境中...";
            UseWaitCursor = true;
            try
            {
                var tools = new[]
                {
                    new { Name = "specify", Required = true, Hint = "uv tool install specify-cli --from git+https://github.com/github/spec-kit.git" },
                    new { Name = "git", Required = false, Hint = "未安裝時專案不會初始化 git 版本庫" },
                    new { Name = "claude", Required = false, Hint = "交付後需用 Claude Code 執行 Spec Kit 指令" }
                };
                var sb = new StringBuilder("環境檢查結果：" + Environment.NewLine);
                bool allRequired = true;
                foreach (var t in tools)
                {
                    string path = await Task.Run(() => SpecKitBootstrapper.FindOnPath(t.Name));
                    if (path == null && t.Required) allRequired = false;
                    sb.AppendLine(path != null
                        ? $"  ✔ {t.Name}：{path}"
                        : $"  {(t.Required ? "✘" : "⚠")} {t.Name}：找不到（{t.Hint}）");
                }
                txtBootstrapLog.Text = sb.ToString();
                lblBootstrapStatus.Text = allRequired ? "環境檢查通過" : "缺少必要工具，無法建立專案";
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void BtnGenerateBootstrapInputs_Click(object sender, EventArgs e)
        {
            if (!ValidateApiSettings()) return;
            if (string.IsNullOrWhiteSpace(txtBootstrapRequirement.Text) && _bootstrapImageBase64 == null)
            {
                MessageBox.Show(this, "請輸入需求說明文字，或載入一張需求相關圖片（至少擇一）。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var userText = new StringBuilder();
            userText.AppendLine("請依系統指示，將以下新專案需求整理成 Spec Kit 的兩份輸入文件。");
            userText.AppendLine($"專案名稱：{txtProjectName.Text.Trim()}");
            userText.AppendLine($"技術棧：{(string.IsNullOrWhiteSpace(txtTechStack.Text) ? "（未指定，請於原則中列為待確認）" : txtTechStack.Text.Trim())}");
            if (_bootstrapImageBase64 != null) userText.AppendLine("（另附一張需求相關圖片，請一併分析）");
            userText.AppendLine();
            userText.AppendLine("需求說明：");
            userText.AppendLine(string.IsNullOrWhiteSpace(txtBootstrapRequirement.Text) ? "（無文字，請以圖片內容為準）" : txtBootstrapRequirement.Text);

            ImageAttachment image = _bootstrapImageBase64 != null
                ? new ImageAttachment { Base64Data = _bootstrapImageBase64, MediaType = _bootstrapImageMediaType }
                : null;

            btnGenerateBootstrapInputs.Enabled = false;
            btnCreateProject.Enabled = false;
            lblBootstrapStatus.Text = "呼叫 Claude AI 中，請稍候...";
            UseWaitCursor = true;
            try
            {
                var client = new AnthropicApiClient(txtApiKey.Text, cmbModel.SelectedItem.ToString());
                // 兩份文件合計較長，提高上限以降低被截斷而缺少第二段標記的機率。
                string result = await client.SendMessageAsync(SkillPrompts.ProjectBootstrapSystemPrompt, userText.ToString(), image, maxTokens: 8000);

                if (!SpecKitBootstrapper.TryParseGeneratedInputs(result, out var constitution, out var feature))
                {
                    lblBootstrapStatus.Text = "回應格式不符";
                    txtBootstrapLog.Text = "模型回應缺少分段標記或內容被截斷，原始回應如下：" + Environment.NewLine + Environment.NewLine + result;
                    MessageBox.Show(this, "模型回應未依格式輸出（缺少分段標記或被截斷），原始回應已顯示於下方紀錄區，請重試或手動填寫。",
                        "產生失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtConstitutionDraft.Text = constitution.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                txtFeatureDescription.Text = feature.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                lblBootstrapStatus.Text = $"已產生，請檢查／修改後按「② 建立專案」（{DateTime.Now:HH:mm:ss}）";
            }
            catch (Exception ex)
            {
                lblBootstrapStatus.Text = "發生錯誤";
                MessageBox.Show(this, ex.Message, "產生失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateBootstrapInputs.Enabled = true;
                btnCreateProject.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private async void BtnCreateProject_Click(object sender, EventArgs e)
        {
            string nameError = SpecKitBootstrapper.ValidateProjectName(txtProjectName.Text.Trim());
            if (nameError != null)
            {
                MessageBox.Show(this, nameError, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtProjectName.Focus();
                return;
            }

            btnGenerateBootstrapInputs.Enabled = false;
            btnCreateProject.Enabled = false;
            btnCopyHandoff.Enabled = false;
            _lastHandoff = null;
            lblBootstrapStatus.Text = "執行 specify init 中，請稍候...";
            txtBootstrapLog.Text = "";
            UseWaitCursor = true;
            try
            {
                var result = await SpecKitBootstrapper.CreateProjectAsync(
                    txtParentDir.Text.Trim(), txtProjectName.Text.Trim(), txtTechStack.Text, (int)numUiFontSize.Value,
                    txtConstitutionDraft.Text, txtFeatureDescription.Text);

                if (!result.Success)
                {
                    lblBootstrapStatus.Text = "建立失敗";
                    txtBootstrapLog.Text = "✘ " + result.Error + Environment.NewLine + Environment.NewLine + result.Log;
                    MessageBox.Show(this, result.Error, "建立失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _lastHandoff = result.Handoff.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                txtBootstrapLog.Text = _lastHandoff + Environment.NewLine + "==== 執行紀錄 ====" + Environment.NewLine + result.Log;
                btnCopyHandoff.Enabled = true;
                lblBootstrapStatus.Text = "專案已建立：" + result.ProjectDir;
            }
            catch (Exception ex)
            {
                lblBootstrapStatus.Text = "發生錯誤";
                MessageBox.Show(this, ex.Message, "建立失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateBootstrapInputs.Enabled = true;
                btnCreateProject.Enabled = true;
                UseWaitCursor = false;
            }
        }

        #endregion

        #region 共用邏輯

        private void ChkShowApiKey_CheckedChanged(object sender, EventArgs e)
        {
            txtApiKey.UseSystemPasswordChar = !chkShowApiKey.Checked;
        }

        private bool ValidateApiSettings()
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show(this, "請先於上方輸入 Anthropic API Key。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtApiKey.Focus();
                return false;
            }
            return true;
        }

        private async Task RunGenerationAsync(
            string systemPrompt,
            string userText,
            ImageAttachment image,
            TextBox outputBox,
            Button generateButton,
            Button saveButton,
            Label statusLabel)
        {
            generateButton.Enabled = false;
            saveButton.Enabled = false;
            statusLabel.Text = "呼叫 Claude AI 中，請稍候...";
            outputBox.Text = "";
            UseWaitCursor = true;

            try
            {
                var client = new AnthropicApiClient(txtApiKey.Text, cmbModel.SelectedItem.ToString());
                string result = await client.SendMessageAsync(systemPrompt, userText, image);

                outputBox.Text = result;
                saveButton.Enabled = !string.IsNullOrWhiteSpace(result);
                statusLabel.Text = $"完成，產生時間：{DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "發生錯誤";
                MessageBox.Show(this, ex.Message, "產生失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                generateButton.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private void SaveMarkdown(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show(this, "沒有可儲存的內容。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new SaveFileDialog
            {
                Title = "另存為 SKILL.md",
                FileName = "SKILL.md",
                Filter = "Markdown 檔案 (*.md)|*.md|所有檔案 (*.*)|*.*"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                File.WriteAllText(dlg.FileName, content, new UTF8Encoding(false));
                MessageBox.Show(this, "已儲存至：" + dlg.FileName, "完成",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        private void MainForm_Load(object sender, EventArgs e) {

        }
    }
}
