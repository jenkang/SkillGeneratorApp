namespace SkillGeneratorApp
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.grpApiSettings = new System.Windows.Forms.GroupBox();
            this.tlpApiSettings = new System.Windows.Forms.TableLayoutPanel();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.chkShowApiKey = new System.Windows.Forms.CheckBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabCode = new System.Windows.Forms.TabPage();
            this.tlpCode = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodeInput = new System.Windows.Forms.Label();
            this.flpCodeToolbar1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoadCodeFile = new System.Windows.Forms.Button();
            this.txtCodeInput = new System.Windows.Forms.TextBox();
            this.flpCodeToolbar2 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerateFromCode = new System.Windows.Forms.Button();
            this.btnSaveCodeSkill = new System.Windows.Forms.Button();
            this.lblCodeStatus = new System.Windows.Forms.Label();
            this.lblCodeOutput = new System.Windows.Forms.Label();
            this.txtCodeOutput = new System.Windows.Forms.TextBox();
            this.tabRequirement = new System.Windows.Forms.TabPage();
            this.tlpRequirement = new System.Windows.Forms.TableLayoutPanel();
            this.lblRequirementInput = new System.Windows.Forms.Label();
            this.txtRequirementText = new System.Windows.Forms.TextBox();
            this.tlpRequirementImage = new System.Windows.Forms.TableLayoutPanel();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.flpRequirementImageButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnClearImage = new System.Windows.Forms.Button();
            this.flpRequirementToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerateFromRequirement = new System.Windows.Forms.Button();
            this.btnSaveRequirementSkill = new System.Windows.Forms.Button();
            this.lblRequirementStatus = new System.Windows.Forms.Label();
            this.txtRequirementOutput = new System.Windows.Forms.TextBox();
            this.tabBootstrap = new System.Windows.Forms.TabPage();
            this.tlpBootstrap = new System.Windows.Forms.TableLayoutPanel();
            this.tlpBootstrapInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.lblParentDir = new System.Windows.Forms.Label();
            this.txtParentDir = new System.Windows.Forms.TextBox();
            this.btnBrowseParentDir = new System.Windows.Forms.Button();
            this.lblTechStack = new System.Windows.Forms.Label();
            this.txtTechStack = new System.Windows.Forms.TextBox();
            this.lblUiFontSize = new System.Windows.Forms.Label();
            this.flpUiFontSize = new System.Windows.Forms.FlowLayoutPanel();
            this.numUiFontSize = new System.Windows.Forms.NumericUpDown();
            this.lblUiFontSizeUnit = new System.Windows.Forms.Label();
            this.grpBootstrapRequirement = new System.Windows.Forms.GroupBox();
            this.txtBootstrapRequirement = new System.Windows.Forms.TextBox();
            this.tlpBootstrapImage = new System.Windows.Forms.TableLayoutPanel();
            this.picBootstrapPreview = new System.Windows.Forms.PictureBox();
            this.flpBootstrapImageButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoadBootstrapImage = new System.Windows.Forms.Button();
            this.btnClearBootstrapImage = new System.Windows.Forms.Button();
            this.flpBootstrapToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCheckEnvironment = new System.Windows.Forms.Button();
            this.btnGenerateBootstrapInputs = new System.Windows.Forms.Button();
            this.btnCreateProject = new System.Windows.Forms.Button();
            this.btnCopyHandoff = new System.Windows.Forms.Button();
            this.lblBootstrapStatus = new System.Windows.Forms.Label();
            this.tlpBootstrapDrafts = new System.Windows.Forms.TableLayoutPanel();
            this.grpConstitutionDraft = new System.Windows.Forms.GroupBox();
            this.txtConstitutionDraft = new System.Windows.Forms.TextBox();
            this.grpFeatureDescription = new System.Windows.Forms.GroupBox();
            this.txtFeatureDescription = new System.Windows.Forms.TextBox();
            this.grpBootstrapLog = new System.Windows.Forms.GroupBox();
            this.txtBootstrapLog = new System.Windows.Forms.TextBox();
            this.tlpRoot.SuspendLayout();
            this.grpApiSettings.SuspendLayout();
            this.tlpApiSettings.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabCode.SuspendLayout();
            this.tlpCode.SuspendLayout();
            this.flpCodeToolbar1.SuspendLayout();
            this.flpCodeToolbar2.SuspendLayout();
            this.tabRequirement.SuspendLayout();
            this.tlpRequirement.SuspendLayout();
            this.tlpRequirementImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.flpRequirementImageButtons.SuspendLayout();
            this.flpRequirementToolbar.SuspendLayout();
            this.tabBootstrap.SuspendLayout();
            this.tlpBootstrap.SuspendLayout();
            this.tlpBootstrapInfo.SuspendLayout();
            this.flpUiFontSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUiFontSize)).BeginInit();
            this.grpBootstrapRequirement.SuspendLayout();
            this.tlpBootstrapImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBootstrapPreview)).BeginInit();
            this.flpBootstrapImageButtons.SuspendLayout();
            this.flpBootstrapToolbar.SuspendLayout();
            this.tlpBootstrapDrafts.SuspendLayout();
            this.grpConstitutionDraft.SuspendLayout();
            this.grpFeatureDescription.SuspendLayout();
            this.grpBootstrapLog.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRoot
            //
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpRoot.Controls.Add(this.grpApiSettings, 0, 0);
            this.tlpRoot.Controls.Add(this.tabMain, 0, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // grpApiSettings
            //
            this.grpApiSettings.Controls.Add(this.tlpApiSettings);
            this.grpApiSettings.AutoSize = true;
            this.grpApiSettings.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpApiSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpApiSettings.Name = "grpApiSettings";
            this.grpApiSettings.Padding = new System.Windows.Forms.Padding(8);
            this.grpApiSettings.Text = "API 設定";
            //
            // tlpApiSettings
            //
            this.tlpApiSettings.ColumnCount = 6;
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpApiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpApiSettings.Controls.Add(this.lblApiKey, 0, 0);
            this.tlpApiSettings.Controls.Add(this.txtApiKey, 1, 0);
            this.tlpApiSettings.Controls.Add(this.chkShowApiKey, 2, 0);
            this.tlpApiSettings.Controls.Add(this.lblModel, 3, 0);
            this.tlpApiSettings.Controls.Add(this.cmbModel, 4, 0);
            this.tlpApiSettings.AutoSize = true;
            this.tlpApiSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpApiSettings.Name = "tlpApiSettings";
            this.tlpApiSettings.RowCount = 1;
            //
            // lblApiKey
            //
            this.lblApiKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Text = "Anthropic API Key：";
            //
            // txtApiKey
            //
            this.txtApiKey.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApiKey.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.UseSystemPasswordChar = true;
            //
            // chkShowApiKey
            //
            this.chkShowApiKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkShowApiKey.AutoSize = true;
            this.chkShowApiKey.Margin = new System.Windows.Forms.Padding(3, 8, 12, 3);
            this.chkShowApiKey.Name = "chkShowApiKey";
            this.chkShowApiKey.Text = "顯示";
            this.chkShowApiKey.CheckedChanged += new System.EventHandler(this.ChkShowApiKey_CheckedChanged);
            //
            // lblModel
            //
            this.lblModel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblModel.AutoSize = true;
            this.lblModel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblModel.Name = "lblModel";
            this.lblModel.Text = "模型：";
            //
            // cmbModel
            //
            this.cmbModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.Items.AddRange(new object[] {
            "claude-sonnet-5",
            "claude-opus-4-8",
            "claude-haiku-4-5-20251001",
            "claude-fable-5"});
            this.cmbModel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(320, 31);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabCode);
            this.tabMain.Controls.Add(this.tabRequirement);
            this.tabMain.Controls.Add(this.tabBootstrap);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F, System.Drawing.FontStyle.Bold);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            //
            // tabCode
            //
            this.tabCode.Controls.Add(this.tlpCode);
            this.tabCode.Name = "tabCode";
            this.tabCode.Text = "需求1：程式碼反轉 SKILL.md";
            //
            // tlpCode
            //
            this.tlpCode.ColumnCount = 1;
            this.tlpCode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpCode.Controls.Add(this.lblCodeInput, 0, 0);
            this.tlpCode.Controls.Add(this.flpCodeToolbar1, 0, 1);
            this.tlpCode.Controls.Add(this.txtCodeInput, 0, 2);
            this.tlpCode.Controls.Add(this.flpCodeToolbar2, 0, 3);
            this.tlpCode.Controls.Add(this.lblCodeOutput, 0, 4);
            this.tlpCode.Controls.Add(this.txtCodeOutput, 0, 5);
            this.tlpCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCode.Name = "tlpCode";
            this.tlpCode.Padding = new System.Windows.Forms.Padding(8);
            this.tlpCode.RowCount = 6;
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpCode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            //
            // lblCodeInput
            //
            this.lblCodeInput.AutoSize = true;
            this.lblCodeInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCodeInput.Name = "lblCodeInput";
            this.lblCodeInput.Text = "貼上程式碼，或點擊「選擇程式碼檔案」載入（可多選）：";
            //
            // flpCodeToolbar1
            //
            this.flpCodeToolbar1.AutoSize = true;
            this.flpCodeToolbar1.Controls.Add(this.btnLoadCodeFile);
            this.flpCodeToolbar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCodeToolbar1.Name = "flpCodeToolbar1";
            //
            // btnLoadCodeFile
            //
            this.btnLoadCodeFile.AutoSize = true;
            this.btnLoadCodeFile.Name = "btnLoadCodeFile";
            this.btnLoadCodeFile.Padding = new System.Windows.Forms.Padding(6);
            this.btnLoadCodeFile.Text = "選擇程式碼檔案...";
            this.btnLoadCodeFile.Click += new System.EventHandler(this.BtnLoadCodeFile_Click);
            //
            // txtCodeInput
            //
            this.txtCodeInput.AcceptsTab = true;
            this.txtCodeInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodeInput.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtCodeInput.Multiline = true;
            this.txtCodeInput.Name = "txtCodeInput";
            this.txtCodeInput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCodeInput.WordWrap = false;
            //
            // flpCodeToolbar2
            //
            this.flpCodeToolbar2.AutoSize = true;
            this.flpCodeToolbar2.Controls.Add(this.btnGenerateFromCode);
            this.flpCodeToolbar2.Controls.Add(this.btnSaveCodeSkill);
            this.flpCodeToolbar2.Controls.Add(this.lblCodeStatus);
            this.flpCodeToolbar2.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCodeToolbar2.Name = "flpCodeToolbar2";
            //
            // btnGenerateFromCode
            //
            this.btnGenerateFromCode.AutoSize = true;
            this.btnGenerateFromCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(87)))));
            this.btnGenerateFromCode.ForeColor = System.Drawing.Color.White;
            this.btnGenerateFromCode.Name = "btnGenerateFromCode";
            this.btnGenerateFromCode.Padding = new System.Windows.Forms.Padding(6);
            this.btnGenerateFromCode.Text = "產生 SKILL.md";
            this.btnGenerateFromCode.Click += new System.EventHandler(this.BtnGenerateFromCode_Click);
            //
            // btnSaveCodeSkill
            //
            this.btnSaveCodeSkill.AutoSize = true;
            this.btnSaveCodeSkill.Enabled = false;
            this.btnSaveCodeSkill.Name = "btnSaveCodeSkill";
            this.btnSaveCodeSkill.Padding = new System.Windows.Forms.Padding(6);
            this.btnSaveCodeSkill.Text = "另存為 SKILL.md...";
            this.btnSaveCodeSkill.Click += new System.EventHandler(this.BtnSaveCodeSkill_Click);
            //
            // lblCodeStatus
            //
            this.lblCodeStatus.AutoSize = true;
            this.lblCodeStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblCodeStatus.Margin = new System.Windows.Forms.Padding(10, 8, 0, 0);
            this.lblCodeStatus.Name = "lblCodeStatus";
            //
            // lblCodeOutput
            //
            this.lblCodeOutput.AutoSize = true;
            this.lblCodeOutput.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.lblCodeOutput.Name = "lblCodeOutput";
            this.lblCodeOutput.Text = "產生結果（SKILL.md 內容）：";
            //
            // txtCodeOutput
            //
            this.txtCodeOutput.BackColor = System.Drawing.Color.White;
            this.txtCodeOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodeOutput.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtCodeOutput.Multiline = true;
            this.txtCodeOutput.Name = "txtCodeOutput";
            this.txtCodeOutput.ReadOnly = true;
            this.txtCodeOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            //
            // tabRequirement
            //
            this.tabRequirement.Controls.Add(this.tlpRequirement);
            this.tabRequirement.Name = "tabRequirement";
            this.tabRequirement.Text = "需求2：文字／圖片需求 → SKILL.md";
            //
            // tlpRequirement
            //
            this.tlpRequirement.ColumnCount = 2;
            this.tlpRequirement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpRequirement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpRequirement.Controls.Add(this.lblRequirementInput, 0, 0);
            this.tlpRequirement.Controls.Add(this.txtRequirementText, 0, 1);
            this.tlpRequirement.Controls.Add(this.tlpRequirementImage, 1, 1);
            this.tlpRequirement.Controls.Add(this.flpRequirementToolbar, 0, 2);
            this.tlpRequirement.Controls.Add(this.txtRequirementOutput, 0, 3);
            this.tlpRequirement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRequirement.Name = "tlpRequirement";
            this.tlpRequirement.Padding = new System.Windows.Forms.Padding(8);
            this.tlpRequirement.RowCount = 4;
            this.tlpRequirement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRequirement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpRequirement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRequirement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpRequirement.SetColumnSpan(this.lblRequirementInput, 2);
            this.tlpRequirement.SetColumnSpan(this.flpRequirementToolbar, 2);
            this.tlpRequirement.SetColumnSpan(this.txtRequirementOutput, 2);
            //
            // lblRequirementInput
            //
            this.lblRequirementInput.AutoSize = true;
            this.lblRequirementInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRequirementInput.Name = "lblRequirementInput";
            this.lblRequirementInput.Text = "輸入需求說明文字（可搭配右側載入需求圖片，例如流程圖／截圖）：";
            //
            // txtRequirementText
            //
            this.txtRequirementText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequirementText.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.txtRequirementText.Multiline = true;
            this.txtRequirementText.Name = "txtRequirementText";
            this.txtRequirementText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // tlpRequirementImage
            //
            this.tlpRequirementImage.ColumnCount = 1;
            this.tlpRequirementImage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpRequirementImage.Controls.Add(this.picPreview, 0, 0);
            this.tlpRequirementImage.Controls.Add(this.flpRequirementImageButtons, 0, 1);
            this.tlpRequirementImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRequirementImage.Name = "tlpRequirementImage";
            this.tlpRequirementImage.RowCount = 3;
            this.tlpRequirementImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRequirementImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRequirementImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            //
            // picPreview
            //
            this.picPreview.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.Name = "picPreview";
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabStop = false;
            //
            // flpRequirementImageButtons
            //
            this.flpRequirementImageButtons.AutoSize = true;
            this.flpRequirementImageButtons.Controls.Add(this.btnLoadImage);
            this.flpRequirementImageButtons.Controls.Add(this.btnClearImage);
            this.flpRequirementImageButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpRequirementImageButtons.Name = "flpRequirementImageButtons";
            //
            // btnLoadImage
            //
            this.btnLoadImage.AutoSize = true;
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Padding = new System.Windows.Forms.Padding(6);
            this.btnLoadImage.Text = "載入需求圖片...";
            this.btnLoadImage.Click += new System.EventHandler(this.BtnLoadImage_Click);
            //
            // btnClearImage
            //
            this.btnClearImage.AutoSize = true;
            this.btnClearImage.Name = "btnClearImage";
            this.btnClearImage.Padding = new System.Windows.Forms.Padding(6);
            this.btnClearImage.Text = "清除圖片";
            this.btnClearImage.Click += new System.EventHandler(this.BtnClearImage_Click);
            //
            // flpRequirementToolbar
            //
            this.flpRequirementToolbar.AutoSize = true;
            this.flpRequirementToolbar.Controls.Add(this.btnGenerateFromRequirement);
            this.flpRequirementToolbar.Controls.Add(this.btnSaveRequirementSkill);
            this.flpRequirementToolbar.Controls.Add(this.lblRequirementStatus);
            this.flpRequirementToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpRequirementToolbar.Name = "flpRequirementToolbar";
            //
            // btnGenerateFromRequirement
            //
            this.btnGenerateFromRequirement.AutoSize = true;
            this.btnGenerateFromRequirement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(87)))));
            this.btnGenerateFromRequirement.ForeColor = System.Drawing.Color.White;
            this.btnGenerateFromRequirement.Name = "btnGenerateFromRequirement";
            this.btnGenerateFromRequirement.Padding = new System.Windows.Forms.Padding(6);
            this.btnGenerateFromRequirement.Text = "產生 SKILL.md";
            this.btnGenerateFromRequirement.Click += new System.EventHandler(this.BtnGenerateFromRequirement_Click);
            //
            // btnSaveRequirementSkill
            //
            this.btnSaveRequirementSkill.AutoSize = true;
            this.btnSaveRequirementSkill.Enabled = false;
            this.btnSaveRequirementSkill.Name = "btnSaveRequirementSkill";
            this.btnSaveRequirementSkill.Padding = new System.Windows.Forms.Padding(6);
            this.btnSaveRequirementSkill.Text = "另存為 SKILL.md...";
            this.btnSaveRequirementSkill.Click += new System.EventHandler(this.BtnSaveRequirementSkill_Click);
            //
            // lblRequirementStatus
            //
            this.lblRequirementStatus.AutoSize = true;
            this.lblRequirementStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblRequirementStatus.Margin = new System.Windows.Forms.Padding(10, 8, 0, 0);
            this.lblRequirementStatus.Name = "lblRequirementStatus";
            //
            // txtRequirementOutput
            //
            this.txtRequirementOutput.BackColor = System.Drawing.Color.White;
            this.txtRequirementOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequirementOutput.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtRequirementOutput.Multiline = true;
            this.txtRequirementOutput.Name = "txtRequirementOutput";
            this.txtRequirementOutput.ReadOnly = true;
            this.txtRequirementOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            //
            // tabBootstrap
            //
            this.tabBootstrap.Controls.Add(this.tlpBootstrap);
            this.tabBootstrap.Name = "tabBootstrap";
            this.tabBootstrap.Text = "需求3：新專案啟動（Spec Kit）";
            //
            // tlpBootstrap
            //
            this.tlpBootstrap.ColumnCount = 2;
            this.tlpBootstrap.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpBootstrap.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpBootstrap.Controls.Add(this.tlpBootstrapInfo, 0, 0);
            this.tlpBootstrap.Controls.Add(this.grpBootstrapRequirement, 0, 1);
            this.tlpBootstrap.Controls.Add(this.tlpBootstrapImage, 1, 1);
            this.tlpBootstrap.Controls.Add(this.flpBootstrapToolbar, 0, 2);
            this.tlpBootstrap.Controls.Add(this.tlpBootstrapDrafts, 0, 3);
            this.tlpBootstrap.Controls.Add(this.grpBootstrapLog, 0, 4);
            this.tlpBootstrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBootstrap.Name = "tlpBootstrap";
            this.tlpBootstrap.Padding = new System.Windows.Forms.Padding(8);
            this.tlpBootstrap.RowCount = 5;
            this.tlpBootstrap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBootstrap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpBootstrap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBootstrap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpBootstrap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpBootstrap.SetColumnSpan(this.tlpBootstrapInfo, 2);
            this.tlpBootstrap.SetColumnSpan(this.flpBootstrapToolbar, 2);
            this.tlpBootstrap.SetColumnSpan(this.tlpBootstrapDrafts, 2);
            this.tlpBootstrap.SetColumnSpan(this.grpBootstrapLog, 2);
            //
            // tlpBootstrapInfo
            //
            this.tlpBootstrapInfo.AutoSize = true;
            this.tlpBootstrapInfo.ColumnCount = 5;
            this.tlpBootstrapInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBootstrapInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpBootstrapInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBootstrapInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpBootstrapInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBootstrapInfo.Controls.Add(this.lblProjectName, 0, 0);
            this.tlpBootstrapInfo.Controls.Add(this.txtProjectName, 1, 0);
            this.tlpBootstrapInfo.Controls.Add(this.lblParentDir, 2, 0);
            this.tlpBootstrapInfo.Controls.Add(this.txtParentDir, 3, 0);
            this.tlpBootstrapInfo.Controls.Add(this.btnBrowseParentDir, 4, 0);
            this.tlpBootstrapInfo.Controls.Add(this.lblTechStack, 0, 1);
            this.tlpBootstrapInfo.Controls.Add(this.txtTechStack, 1, 1);
            this.tlpBootstrapInfo.Controls.Add(this.lblUiFontSize, 2, 1);
            this.tlpBootstrapInfo.Controls.Add(this.flpUiFontSize, 3, 1);
            this.tlpBootstrapInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBootstrapInfo.Name = "tlpBootstrapInfo";
            this.tlpBootstrapInfo.RowCount = 2;
            this.tlpBootstrapInfo.SetColumnSpan(this.flpUiFontSize, 2);
            //
            // lblProjectName
            //
            this.lblProjectName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProjectName.AutoSize = true;
            this.lblProjectName.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Text = "專案名稱：";
            //
            // txtProjectName
            //
            this.txtProjectName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProjectName.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.txtProjectName.Name = "txtProjectName";
            //
            // lblParentDir
            //
            this.lblParentDir.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblParentDir.AutoSize = true;
            this.lblParentDir.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblParentDir.Name = "lblParentDir";
            this.lblParentDir.Text = "建立於：";
            //
            // txtParentDir
            //
            this.txtParentDir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtParentDir.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.txtParentDir.Name = "txtParentDir";
            //
            // btnBrowseParentDir
            //
            this.btnBrowseParentDir.AutoSize = true;
            this.btnBrowseParentDir.Name = "btnBrowseParentDir";
            this.btnBrowseParentDir.Text = "瀏覽...";
            this.btnBrowseParentDir.Click += new System.EventHandler(this.BtnBrowseParentDir_Click);
            //
            // lblTechStack
            //
            this.lblTechStack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTechStack.AutoSize = true;
            this.lblTechStack.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblTechStack.Name = "lblTechStack";
            this.lblTechStack.Text = "技術棧：";
            //
            // txtTechStack
            //
            this.txtTechStack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTechStack.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.txtTechStack.Name = "txtTechStack";
            //
            // lblUiFontSize
            //
            this.lblUiFontSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUiFontSize.AutoSize = true;
            this.lblUiFontSize.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblUiFontSize.Name = "lblUiFontSize";
            this.lblUiFontSize.Text = "UI 字型大小：";
            //
            // flpUiFontSize
            //
            this.flpUiFontSize.AutoSize = true;
            this.flpUiFontSize.Controls.Add(this.numUiFontSize);
            this.flpUiFontSize.Controls.Add(this.lblUiFontSizeUnit);
            this.flpUiFontSize.Margin = new System.Windows.Forms.Padding(0);
            this.flpUiFontSize.Name = "flpUiFontSize";
            //
            // numUiFontSize
            //
            // 範圍與預設值須與 SpecKitBootstrapper.Min/Max/DefaultUiFontSizePt 一致（6／72／14）；
            // 超出 Bootstrapper 範圍時建立專案會明確報錯。
            this.numUiFontSize.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.numUiFontSize.Maximum = new decimal(new int[] {
            72,
            0,
            0,
            0});
            this.numUiFontSize.Minimum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numUiFontSize.Name = "numUiFontSize";
            this.numUiFontSize.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.numUiFontSize.Width = 60;
            //
            // lblUiFontSizeUnit
            //
            this.lblUiFontSizeUnit.AutoSize = true;
            this.lblUiFontSizeUnit.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblUiFontSizeUnit.Name = "lblUiFontSizeUnit";
            this.lblUiFontSizeUnit.Text = "pt（UI 設計階段線框與實作畫面的基本字型）";
            //
            // grpBootstrapRequirement
            //
            this.grpBootstrapRequirement.Controls.Add(this.txtBootstrapRequirement);
            this.grpBootstrapRequirement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBootstrapRequirement.Name = "grpBootstrapRequirement";
            this.grpBootstrapRequirement.Text = "需求說明（可搭配右側圖片）";
            //
            // txtBootstrapRequirement
            //
            this.txtBootstrapRequirement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBootstrapRequirement.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.txtBootstrapRequirement.Multiline = true;
            this.txtBootstrapRequirement.Name = "txtBootstrapRequirement";
            this.txtBootstrapRequirement.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // tlpBootstrapImage
            //
            this.tlpBootstrapImage.ColumnCount = 1;
            this.tlpBootstrapImage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBootstrapImage.Controls.Add(this.picBootstrapPreview, 0, 0);
            this.tlpBootstrapImage.Controls.Add(this.flpBootstrapImageButtons, 0, 1);
            this.tlpBootstrapImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBootstrapImage.Name = "tlpBootstrapImage";
            this.tlpBootstrapImage.RowCount = 2;
            this.tlpBootstrapImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBootstrapImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            //
            // picBootstrapPreview
            //
            this.picBootstrapPreview.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picBootstrapPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBootstrapPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBootstrapPreview.Name = "picBootstrapPreview";
            this.picBootstrapPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBootstrapPreview.TabStop = false;
            //
            // flpBootstrapImageButtons
            //
            this.flpBootstrapImageButtons.AutoSize = true;
            this.flpBootstrapImageButtons.Controls.Add(this.btnLoadBootstrapImage);
            this.flpBootstrapImageButtons.Controls.Add(this.btnClearBootstrapImage);
            this.flpBootstrapImageButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBootstrapImageButtons.Name = "flpBootstrapImageButtons";
            //
            // btnLoadBootstrapImage
            //
            this.btnLoadBootstrapImage.AutoSize = true;
            this.btnLoadBootstrapImage.Name = "btnLoadBootstrapImage";
            this.btnLoadBootstrapImage.Padding = new System.Windows.Forms.Padding(6);
            this.btnLoadBootstrapImage.Text = "載入需求圖片...";
            this.btnLoadBootstrapImage.Click += new System.EventHandler(this.BtnLoadBootstrapImage_Click);
            //
            // btnClearBootstrapImage
            //
            this.btnClearBootstrapImage.AutoSize = true;
            this.btnClearBootstrapImage.Name = "btnClearBootstrapImage";
            this.btnClearBootstrapImage.Padding = new System.Windows.Forms.Padding(6);
            this.btnClearBootstrapImage.Text = "清除圖片";
            this.btnClearBootstrapImage.Click += new System.EventHandler(this.BtnClearBootstrapImage_Click);
            //
            // flpBootstrapToolbar
            //
            this.flpBootstrapToolbar.AutoSize = true;
            this.flpBootstrapToolbar.Controls.Add(this.btnCheckEnvironment);
            this.flpBootstrapToolbar.Controls.Add(this.btnGenerateBootstrapInputs);
            this.flpBootstrapToolbar.Controls.Add(this.btnCreateProject);
            this.flpBootstrapToolbar.Controls.Add(this.btnCopyHandoff);
            this.flpBootstrapToolbar.Controls.Add(this.lblBootstrapStatus);
            this.flpBootstrapToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBootstrapToolbar.Name = "flpBootstrapToolbar";
            //
            // btnCheckEnvironment
            //
            this.btnCheckEnvironment.AutoSize = true;
            this.btnCheckEnvironment.Name = "btnCheckEnvironment";
            this.btnCheckEnvironment.Padding = new System.Windows.Forms.Padding(6);
            this.btnCheckEnvironment.Text = "檢查環境";
            this.btnCheckEnvironment.Click += new System.EventHandler(this.BtnCheckEnvironment_Click);
            //
            // btnGenerateBootstrapInputs
            //
            this.btnGenerateBootstrapInputs.AutoSize = true;
            this.btnGenerateBootstrapInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(87)))));
            this.btnGenerateBootstrapInputs.ForeColor = System.Drawing.Color.White;
            this.btnGenerateBootstrapInputs.Name = "btnGenerateBootstrapInputs";
            this.btnGenerateBootstrapInputs.Padding = new System.Windows.Forms.Padding(6);
            this.btnGenerateBootstrapInputs.Text = "① 產生 Spec Kit 輸入";
            this.btnGenerateBootstrapInputs.Click += new System.EventHandler(this.BtnGenerateBootstrapInputs_Click);
            //
            // btnCreateProject
            //
            this.btnCreateProject.AutoSize = true;
            this.btnCreateProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(87)))));
            this.btnCreateProject.ForeColor = System.Drawing.Color.White;
            this.btnCreateProject.Name = "btnCreateProject";
            this.btnCreateProject.Padding = new System.Windows.Forms.Padding(6);
            this.btnCreateProject.Text = "② 建立專案";
            this.btnCreateProject.Click += new System.EventHandler(this.BtnCreateProject_Click);
            //
            // btnCopyHandoff
            //
            this.btnCopyHandoff.AutoSize = true;
            this.btnCopyHandoff.Enabled = false;
            this.btnCopyHandoff.Name = "btnCopyHandoff";
            this.btnCopyHandoff.Padding = new System.Windows.Forms.Padding(6);
            this.btnCopyHandoff.Text = "複製交付指令";
            this.btnCopyHandoff.Click += new System.EventHandler(this.BtnCopyHandoff_Click);
            //
            // lblBootstrapStatus
            //
            this.lblBootstrapStatus.AutoSize = true;
            this.lblBootstrapStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblBootstrapStatus.Margin = new System.Windows.Forms.Padding(10, 8, 0, 0);
            this.lblBootstrapStatus.Name = "lblBootstrapStatus";
            //
            // tlpBootstrapDrafts
            //
            this.tlpBootstrapDrafts.ColumnCount = 2;
            this.tlpBootstrapDrafts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBootstrapDrafts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBootstrapDrafts.Controls.Add(this.grpConstitutionDraft, 0, 0);
            this.tlpBootstrapDrafts.Controls.Add(this.grpFeatureDescription, 1, 0);
            this.tlpBootstrapDrafts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBootstrapDrafts.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBootstrapDrafts.Name = "tlpBootstrapDrafts";
            this.tlpBootstrapDrafts.RowCount = 1;
            //
            // grpConstitutionDraft
            //
            this.grpConstitutionDraft.Controls.Add(this.txtConstitutionDraft);
            this.grpConstitutionDraft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpConstitutionDraft.Name = "grpConstitutionDraft";
            this.grpConstitutionDraft.Text = "專案原則草稿（constitution，可編輯）";
            //
            // txtConstitutionDraft
            //
            this.txtConstitutionDraft.BackColor = System.Drawing.Color.White;
            this.txtConstitutionDraft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConstitutionDraft.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtConstitutionDraft.Multiline = true;
            this.txtConstitutionDraft.Name = "txtConstitutionDraft";
            this.txtConstitutionDraft.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            //
            // grpFeatureDescription
            //
            this.grpFeatureDescription.Controls.Add(this.txtFeatureDescription);
            this.grpFeatureDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFeatureDescription.Name = "grpFeatureDescription";
            this.grpFeatureDescription.Text = "功能描述（specify，可編輯）";
            //
            // txtFeatureDescription
            //
            this.txtFeatureDescription.BackColor = System.Drawing.Color.White;
            this.txtFeatureDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFeatureDescription.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtFeatureDescription.Multiline = true;
            this.txtFeatureDescription.Name = "txtFeatureDescription";
            this.txtFeatureDescription.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            //
            // grpBootstrapLog
            //
            this.grpBootstrapLog.Controls.Add(this.txtBootstrapLog);
            this.grpBootstrapLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBootstrapLog.Name = "grpBootstrapLog";
            this.grpBootstrapLog.Text = "執行紀錄／交付指令";
            //
            // txtBootstrapLog
            //
            this.txtBootstrapLog.BackColor = System.Drawing.Color.White;
            this.txtBootstrapLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBootstrapLog.Font = new System.Drawing.Font("Consolas", 14F);
            this.txtBootstrapLog.Multiline = true;
            this.txtBootstrapLog.Name = "txtBootstrapLog";
            this.txtBootstrapLog.ReadOnly = true;
            this.txtBootstrapLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtBootstrapLog.WordWrap = false;
            //
            // MainForm
            //
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.MinimumSize = new System.Drawing.Size(880, 620);
            this.Name = "MainForm";
            this.Size = new System.Drawing.Size(1040, 780);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agent Skill 產生器（SKILL.md Generator）";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tlpRoot.ResumeLayout(false);
            this.grpApiSettings.ResumeLayout(false);
            this.tlpApiSettings.ResumeLayout(false);
            this.tlpApiSettings.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabCode.ResumeLayout(false);
            this.tlpCode.ResumeLayout(false);
            this.tlpCode.PerformLayout();
            this.flpCodeToolbar1.ResumeLayout(false);
            this.flpCodeToolbar1.PerformLayout();
            this.flpCodeToolbar2.ResumeLayout(false);
            this.flpCodeToolbar2.PerformLayout();
            this.tabRequirement.ResumeLayout(false);
            this.tlpRequirement.ResumeLayout(false);
            this.tlpRequirement.PerformLayout();
            this.tlpRequirementImage.ResumeLayout(false);
            this.tlpRequirementImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.flpRequirementImageButtons.ResumeLayout(false);
            this.flpRequirementImageButtons.PerformLayout();
            this.flpRequirementToolbar.ResumeLayout(false);
            this.flpRequirementToolbar.PerformLayout();
            this.tabBootstrap.ResumeLayout(false);
            this.tlpBootstrap.ResumeLayout(false);
            this.tlpBootstrap.PerformLayout();
            this.tlpBootstrapInfo.ResumeLayout(false);
            this.tlpBootstrapInfo.PerformLayout();
            this.flpUiFontSize.ResumeLayout(false);
            this.flpUiFontSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUiFontSize)).EndInit();
            this.grpBootstrapRequirement.ResumeLayout(false);
            this.grpBootstrapRequirement.PerformLayout();
            this.tlpBootstrapImage.ResumeLayout(false);
            this.tlpBootstrapImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBootstrapPreview)).EndInit();
            this.flpBootstrapImageButtons.ResumeLayout(false);
            this.flpBootstrapImageButtons.PerformLayout();
            this.flpBootstrapToolbar.ResumeLayout(false);
            this.flpBootstrapToolbar.PerformLayout();
            this.tlpBootstrapDrafts.ResumeLayout(false);
            this.grpConstitutionDraft.ResumeLayout(false);
            this.grpConstitutionDraft.PerformLayout();
            this.grpFeatureDescription.ResumeLayout(false);
            this.grpFeatureDescription.PerformLayout();
            this.grpBootstrapLog.ResumeLayout(false);
            this.grpBootstrapLog.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.GroupBox grpApiSettings;
        private System.Windows.Forms.TableLayoutPanel tlpApiSettings;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.CheckBox chkShowApiKey;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabCode;
        private System.Windows.Forms.TableLayoutPanel tlpCode;
        private System.Windows.Forms.Label lblCodeInput;
        private System.Windows.Forms.FlowLayoutPanel flpCodeToolbar1;
        private System.Windows.Forms.Button btnLoadCodeFile;
        private System.Windows.Forms.TextBox txtCodeInput;
        private System.Windows.Forms.FlowLayoutPanel flpCodeToolbar2;
        private System.Windows.Forms.Button btnGenerateFromCode;
        private System.Windows.Forms.Button btnSaveCodeSkill;
        private System.Windows.Forms.Label lblCodeStatus;
        private System.Windows.Forms.Label lblCodeOutput;
        private System.Windows.Forms.TextBox txtCodeOutput;
        private System.Windows.Forms.TabPage tabRequirement;
        private System.Windows.Forms.TableLayoutPanel tlpRequirement;
        private System.Windows.Forms.Label lblRequirementInput;
        private System.Windows.Forms.TextBox txtRequirementText;
        private System.Windows.Forms.TableLayoutPanel tlpRequirementImage;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.FlowLayoutPanel flpRequirementImageButtons;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnClearImage;
        private System.Windows.Forms.FlowLayoutPanel flpRequirementToolbar;
        private System.Windows.Forms.Button btnGenerateFromRequirement;
        private System.Windows.Forms.Button btnSaveRequirementSkill;
        private System.Windows.Forms.Label lblRequirementStatus;
        private System.Windows.Forms.TextBox txtRequirementOutput;
        private System.Windows.Forms.TabPage tabBootstrap;
        private System.Windows.Forms.TableLayoutPanel tlpBootstrap;
        private System.Windows.Forms.TableLayoutPanel tlpBootstrapInfo;
        private System.Windows.Forms.Label lblProjectName;
        private System.Windows.Forms.TextBox txtProjectName;
        private System.Windows.Forms.Label lblParentDir;
        private System.Windows.Forms.TextBox txtParentDir;
        private System.Windows.Forms.Button btnBrowseParentDir;
        private System.Windows.Forms.Label lblTechStack;
        private System.Windows.Forms.TextBox txtTechStack;
        private System.Windows.Forms.Label lblUiFontSize;
        private System.Windows.Forms.FlowLayoutPanel flpUiFontSize;
        private System.Windows.Forms.NumericUpDown numUiFontSize;
        private System.Windows.Forms.Label lblUiFontSizeUnit;
        private System.Windows.Forms.GroupBox grpBootstrapRequirement;
        private System.Windows.Forms.TextBox txtBootstrapRequirement;
        private System.Windows.Forms.TableLayoutPanel tlpBootstrapImage;
        private System.Windows.Forms.PictureBox picBootstrapPreview;
        private System.Windows.Forms.FlowLayoutPanel flpBootstrapImageButtons;
        private System.Windows.Forms.Button btnLoadBootstrapImage;
        private System.Windows.Forms.Button btnClearBootstrapImage;
        private System.Windows.Forms.FlowLayoutPanel flpBootstrapToolbar;
        private System.Windows.Forms.Button btnCheckEnvironment;
        private System.Windows.Forms.Button btnGenerateBootstrapInputs;
        private System.Windows.Forms.Button btnCreateProject;
        private System.Windows.Forms.Button btnCopyHandoff;
        private System.Windows.Forms.Label lblBootstrapStatus;
        private System.Windows.Forms.TableLayoutPanel tlpBootstrapDrafts;
        private System.Windows.Forms.GroupBox grpConstitutionDraft;
        private System.Windows.Forms.TextBox txtConstitutionDraft;
        private System.Windows.Forms.GroupBox grpFeatureDescription;
        private System.Windows.Forms.TextBox txtFeatureDescription;
        private System.Windows.Forms.GroupBox grpBootstrapLog;
        private System.Windows.Forms.TextBox txtBootstrapLog;
    }
}
