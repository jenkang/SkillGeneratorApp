using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SkillGeneratorApp
{
    /// <summary>外部指令執行結果。</summary>
    public class ProcessResult
    {
        public int ExitCode { get; set; }
        public string Output { get; set; }
        public bool TimedOut { get; set; }
    }

    /// <summary>建立專案的結果；Success 為 false 時 Error 說明原因，Log 保留完整執行紀錄。</summary>
    public class BootstrapResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public string ProjectDir { get; set; }
        public string Handoff { get; set; }
        public string Log { get; set; }
    }

    /// <summary>
    /// 以 GitHub Spec Kit（specify CLI）建立新專案骨架，並寫入交付給 Claude Code 的輸入文件。
    /// 本類別只做確定性工作（檢查、執行指令、寫檔）；需求整理由 Claude API 在呼叫端完成。
    /// </summary>
    public static class SpecKitBootstrapper
    {
        public const string ConstitutionMarker = "<<<CONSTITUTION>>>";
        public const string FeatureMarker = "<<<FEATURE>>>";

        /// <summary>
        /// 交付流程依序的步驟名稱（不含前綴）。clarify／analyze 為 Spec Kit 的選用檢查步驟，
        /// 分別放在 plan 前（釐清規格模糊處）與 implement 前（跨文件一致性檢查）。
        /// </summary>
        public static readonly string[] WorkflowSteps = { "constitution", "specify", "clarify", "plan", "tasks", "analyze", "implement" };

        private const string InputDirRelative = @"docs\spec-kit-input";
        private const string ConstitutionFileName = "constitution-draft.md";
        private const string FeatureFileName = "feature-description.md";
        private static readonly TimeSpan InitTimeout = TimeSpan.FromMinutes(5);
        private const string UiDir = "docs/ui";

        /// <summary>寫入新專案根目錄的上版腳本檔名。</summary>
        public const string ShipScriptFileName = "上版.ps1";
        private const string ShipScriptResourceName = "SkillGeneratorApp.Templates.ship.ps1";

        /// <summary>
        /// 取得內嵌的通用上版腳本內容（Templates\上版.ps1）。
        /// 資源遺失代表建置設定壞了，拋 InvalidOperationException 而非回傳空字串，避免寫出空腳本。
        /// </summary>
        public static string GetShipScriptTemplate()
        {
            var assembly = typeof(SpecKitBootstrapper).Assembly;
            using (var stream = assembly.GetManifestResourceStream(ShipScriptResourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException("找不到內嵌資源 " + ShipScriptResourceName + "，請檢查 csproj 的 EmbeddedResource 設定。");
                using (var reader = new StreamReader(stream, Encoding.UTF8, true))
                    return reader.ReadToEnd();
            }
        }

        /// <summary>
        /// 將上版腳本寫入 projectDir 根目錄。檔案已存在時不覆寫並回傳 false。
        /// 以 UTF-8「含 BOM」寫入：Windows PowerShell 5.1 讀無 BOM 檔會以 Big5 解讀，中文訊息與規則會變亂碼。
        /// </summary>
        public static bool WriteShipScript(string projectDir)
        {
            string path = Path.Combine(projectDir, ShipScriptFileName);
            if (File.Exists(path)) return false;
            File.WriteAllText(path, GetShipScriptTemplate(), new UTF8Encoding(true));
            return true;
        }

        /// <summary>UI 基本字型大小（pt）的預設值與允許範圍。用 pt 是因為 CSS 與 WinForms 等桌面框架皆可直接使用。</summary>
        public const int DefaultUiFontSizePt = 14;
        public const int MinUiFontSizePt = 6;
        public const int MaxUiFontSizePt = 72;

        /// <summary>
        /// 產生 UI 設計步驟的提示詞；字型大小會寫入線框 CSS 與 UI 基準，實作階段沿用。
        /// 回傳值須維持單行，使用者才能整行貼進 Claude Code。
        /// </summary>
        public static string BuildUiDesignPrompt(int uiFontSizePt)
        {
            string size = uiFontSizePt + "pt";
            return "請依 specs/ 下最新功能的 spec.md 與 plan.md 產出基本 UI 線框：每個主要畫面一個靜態 HTML 檔存於 " + UiDir +
                "/（只含版面、欄位、按鈕與畫面間連結，不含業務邏輯；基本字型大小 " + size +
                "，以共用 CSS 設定 body { font-size: " + size + " }，除此之外不含正式樣式），並建立 " + UiDir +
                "/README.md 列出畫面清單、對應的功能需求、畫面流程與 UI 基準（基本字型 " + size +
                "，實作畫面須沿用）；完成後在 plan.md 加上 " + UiDir + "/ 的連結，並請我確認";
        }

        /// <summary>
        /// 驗證專案名稱；合法回傳 null，否則回傳錯誤訊息。
        /// 限英數與 . _ -，因為名稱會直接成為資料夾名與 specify 的命令列參數。
        /// </summary>
        public static string ValidateProjectName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "專案名稱不可空白。";
            if (!Regex.IsMatch(name, @"^[A-Za-z0-9][A-Za-z0-9._-]*$"))
                return "專案名稱只能使用英數字與 . _ -，且須以英數字開頭。";
            return null;
        }

        /// <summary>
        /// 從模型回應中依標記切出「專案原則草稿」與「功能描述」。
        /// 任一標記缺少或內容為空即回傳 false（通常代表模型未照格式或輸出被截斷）。
        /// </summary>
        public static bool TryParseGeneratedInputs(string text, out string constitution, out string feature)
        {
            constitution = null;
            feature = null;
            if (string.IsNullOrEmpty(text)) return false;

            int c = text.IndexOf(ConstitutionMarker, StringComparison.Ordinal);
            int f = text.IndexOf(FeatureMarker, StringComparison.Ordinal);
            if (c < 0 || f < 0 || f < c) return false;

            constitution = text.Substring(c + ConstitutionMarker.Length, f - c - ConstitutionMarker.Length).Trim();
            feature = text.Substring(f + FeatureMarker.Length).Trim();
            return constitution.Length > 0 && feature.Length > 0;
        }

        /// <summary>以 where.exe 尋找 PATH 上的執行檔，找不到回傳 null。</summary>
        public static string FindOnPath(string exeName)
        {
            try
            {
                var r = RunProcess("where.exe", exeName, null, TimeSpan.FromSeconds(10));
                if (r.ExitCode != 0) return null;
                return r.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 依 specify 版本的 help 內容組出 init 參數。
        /// 舊版用 --ai、新版用 --integration；--non-interactive 缺少時新版會預設選 Copilot，故有就必加。
        /// </summary>
        public static string BuildInitArguments(string projectName, string initHelpText)
        {
            string help = initHelpText ?? "";
            var sb = new StringBuilder();
            sb.Append("init \"").Append(projectName).Append('"');
            sb.Append(help.Contains("--integration") ? " --integration claude" : " --ai claude");
            if (help.Contains("--script")) sb.Append(" --script ps");
            if (help.Contains("--non-interactive")) sb.Append(" --non-interactive");
            // 是否安裝 Claude Code 由 App 的環境檢查提示，避免 GUI 行程 PATH 與終端不同而誤判失敗。
            if (help.Contains("--ignore-agent-tools")) sb.Append(" --ignore-agent-tools");
            return sb.ToString();
        }

        /// <summary>
        /// 掃描專案的 .claude/skills（新版）與 .claude/commands（舊版），找出各步驟實際的 slash command 名稱。
        /// 找不到的步驟不會出現在回傳字典中。
        /// </summary>
        public static Dictionary<string, string> DetectCommands(string projectDir)
        {
            var names = new List<string>();
            string skillsDir = Path.Combine(projectDir, ".claude", "skills");
            if (Directory.Exists(skillsDir))
                names.AddRange(Directory.GetDirectories(skillsDir).Select(Path.GetFileName));
            string commandsDir = Path.Combine(projectDir, ".claude", "commands");
            if (Directory.Exists(commandsDir))
                names.AddRange(Directory.GetFiles(commandsDir, "*.md").Select(Path.GetFileNameWithoutExtension));

            var result = new Dictionary<string, string>();
            foreach (var step in WorkflowSteps)
            {
                // 名稱形如 speckit-plan、speckit.plan 或 plan；取最後一段比對，避免 plan 誤配到 xxx-planning。
                string match = names.FirstOrDefault(n => LastSegment(n).Equals(step, StringComparison.OrdinalIgnoreCase));
                if (match != null) result[step] = "/" + match;
            }
            return result;
        }

        /// <summary>產生交付給使用者在 Claude Code 中依序執行的指令說明。</summary>
        public static string BuildHandoff(string projectDir, Dictionary<string, string> commands, string techStack, int uiFontSizePt)
        {
            string Cmd(string step) => commands.TryGetValue(step, out var c) ? c : "/speckit-" + step;
            string stack = string.IsNullOrWhiteSpace(techStack) ? "依 constitution 與規格選擇合適技術棧" : techStack.Trim();

            var sb = new StringBuilder();
            sb.AppendLine("# 於終端機執行：");
            sb.AppendLine($"cd \"{projectDir}\"");
            sb.AppendLine("claude");
            sb.AppendLine();
            sb.AppendLine("# 進入 Claude Code 後依序執行（每步完成並人工確認產出後再進下一步）：");
            sb.AppendLine($"{Cmd("constitution")} 依 docs/spec-kit-input/{ConstitutionFileName} 建立專案原則");
            sb.AppendLine($"{Cmd("specify")} 依 docs/spec-kit-input/{FeatureFileName} 撰寫功能規格");
            // 說明放在指令上一行：同行附註會在整行貼上時被當成指令參數送出。
            sb.AppendLine("# （選用）釐清規格模糊處，建議在 plan 前執行：");
            sb.AppendLine(Cmd("clarify"));
            sb.AppendLine($"{Cmd("plan")} 技術棧：{stack}");
            // Spec Kit 無 UI 設計指令，以單行提示詞交給 Claude Code；放在 plan 後才知道平台（Web/桌面），放在 tasks 前讓任務能對應畫面。
            sb.AppendLine("# （有使用者介面的專案）UI 設計：產出基本 UI 線框，經人工確認後再拆任務：");
            sb.AppendLine(BuildUiDesignPrompt(uiFontSizePt));
            sb.AppendLine($"{Cmd("tasks")} 若有 {UiDir}/，每個畫面須有對應任務，畫面結構以線框為準");
            sb.AppendLine("# （選用）檢查 spec／plan／tasks 一致性，建議在 implement 前執行：");
            sb.AppendLine($"{Cmd("analyze")} 若有 {UiDir}/，一併檢查畫面與 spec／tasks 是否一致");
            sb.AppendLine(Cmd("implement"));

            var missing = WorkflowSteps.Where(s => !commands.ContainsKey(s)).ToList();
            if (missing.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"# ⚠ 未在 .claude 中偵測到以下步驟的指令，上方為推測名稱，請以 Claude Code 中 / 選單為準：{string.Join(", ", missing)}");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 建立專案：執行 specify init、寫入輸入文件與 CLAUDE.md、git init、產生交付指令。
        /// 失敗不拋例外，以 BootstrapResult.Success=false 回報；目標資料夾已存在時不做任何事。
        /// </summary>
        public static async Task<BootstrapResult> CreateProjectAsync(
            string parentDir, string projectName, string techStack, int uiFontSizePt, string constitution, string feature)
        {
            var log = new StringBuilder();
            var result = new BootstrapResult();

            BootstrapResult Fail(string error)
            {
                result.Success = false;
                result.Error = error;
                result.Log = log.ToString();
                return result;
            }

            string nameError = ValidateProjectName(projectName);
            if (nameError != null) return Fail(nameError);
            if (string.IsNullOrWhiteSpace(parentDir) || !Directory.Exists(parentDir))
                return Fail("父目錄不存在：" + parentDir);
            if (uiFontSizePt < MinUiFontSizePt || uiFontSizePt > MaxUiFontSizePt)
                return Fail($"UI 字型大小須介於 {MinUiFontSizePt}～{MaxUiFontSizePt} pt：{uiFontSizePt}");
            if (string.IsNullOrWhiteSpace(constitution) || string.IsNullOrWhiteSpace(feature))
                return Fail("專案原則草稿與功能描述皆不可空白，請先產生或手動填寫。");

            string projectDir = Path.Combine(parentDir, projectName);
            result.ProjectDir = projectDir;
            if (Directory.Exists(projectDir) || File.Exists(projectDir))
                return Fail("目標資料夾已存在，為避免覆寫既有內容已中止：" + projectDir);

            string specify = FindOnPath("specify");
            if (specify == null)
                return Fail("找不到 specify 指令。請先安裝：uv tool install specify-cli --from git+https://github.com/github/spec-kit.git");

            var help = await Task.Run(() => RunProcess(specify, "init --help", parentDir, TimeSpan.FromSeconds(60)));
            string args = BuildInitArguments(projectName, help.Output);
            log.AppendLine($"> specify {args}");

            var init = await Task.Run(() => RunProcess(specify, args, parentDir, InitTimeout));
            log.AppendLine(init.Output);
            if (init.TimedOut)
                return Fail($"specify init 超過 {InitTimeout.TotalMinutes} 分鐘未結束，已強制終止。");
            if (init.ExitCode != 0)
                return Fail($"specify init 失敗（exit code {init.ExitCode}），詳見執行紀錄。");
            // exit 0 不代表真的建好；以骨架目錄是否存在做最終判定。
            if (!Directory.Exists(Path.Combine(projectDir, ".specify")))
                return Fail("specify init 回報成功，但未產生 .specify 目錄，請檢查執行紀錄。");

            var utf8 = new UTF8Encoding(false);
            string inputDir = Path.Combine(projectDir, InputDirRelative);
            Directory.CreateDirectory(inputDir);
            File.WriteAllText(Path.Combine(inputDir, ConstitutionFileName), constitution, utf8);
            File.WriteAllText(Path.Combine(inputDir, FeatureFileName), feature, utf8);
            log.AppendLine($"已寫入 {InputDirRelative}\\{ConstitutionFileName}、{FeatureFileName}");

            string claudeMd = Path.Combine(projectDir, "CLAUDE.md");
            if (!File.Exists(claudeMd))
            {
                File.WriteAllText(claudeMd, BuildClaudeMd(projectName, techStack, uiFontSizePt), utf8);
                log.AppendLine("已建立 CLAUDE.md");
            }
            else
            {
                log.AppendLine("CLAUDE.md 已存在（由 specify 產生），保留不覆寫");
            }

            log.AppendLine(WriteShipScript(projectDir)
                ? $"已建立 {ShipScriptFileName}（上版：.\\{ShipScriptFileName} \"feat: 描述\"）"
                : $"{ShipScriptFileName} 已存在，保留不覆寫");

            if (!Directory.Exists(Path.Combine(projectDir, ".git")))
            {
                string git = FindOnPath("git");
                if (git == null)
                {
                    log.AppendLine("⚠ 找不到 git，未初始化版本庫");
                }
                else
                {
                    var gi = await Task.Run(() => RunProcess(git, "init", projectDir, TimeSpan.FromSeconds(60)));
                    log.AppendLine("> git init");
                    log.AppendLine(gi.Output);
                    if (gi.ExitCode != 0) log.AppendLine($"⚠ git init 失敗（exit code {gi.ExitCode}）");
                }
            }

            result.Handoff = BuildHandoff(projectDir, DetectCommands(projectDir), techStack, uiFontSizePt);
            result.Success = true;
            result.Log = log.ToString();
            return result;
        }

        private static string BuildClaudeMd(string projectName, string techStack, int uiFontSizePt)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# CLAUDE.md");
            sb.AppendLine();
            sb.AppendLine("This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.");
            sb.AppendLine();
            sb.AppendLine($"## 專案：{projectName}");
            sb.AppendLine();
            if (!string.IsNullOrWhiteSpace(techStack))
                sb.AppendLine($"預定技術棧：{techStack.Trim()}").AppendLine();
            sb.AppendLine("## 開發流程（Spec Kit）");
            sb.AppendLine();
            sb.AppendLine("- 專案原則：`.specify/memory/constitution.md`（初稿見 `docs/spec-kit-input/constitution-draft.md`）");
            sb.AppendLine("- 功能規格、計畫、任務：`specs/<feature>/` 下的 spec.md / plan.md / tasks.md，由 Spec Kit 指令產生");
            sb.AppendLine($"- UI 線框：`docs/ui/`（plan 後、tasks 前產出；實作畫面以此為準，變更畫面先改線框；基本字型大小 {uiFontSizePt}pt）");
            sb.AppendLine("- 實作前須先有對應 tasks.md；規格與實作不符時先改規格再改程式");
            sb.AppendLine();
            sb.AppendLine("> 本檔為初始骨架，建置、測試指令與架構說明待技術計畫確定後補上。");
            return sb.ToString();
        }

        private static string LastSegment(string name)
        {
            int i = name.LastIndexOfAny(new[] { '-', '.' });
            return i >= 0 ? name.Substring(i + 1) : name;
        }

        /// <summary>
        /// 同步執行外部程式並合併 stdout/stderr。stdin 立即關閉，讓任何互動提示直接失敗而非卡住。
        /// </summary>
        private static ProcessResult RunProcess(string fileName, string arguments, string workingDir, TimeSpan timeout)
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            if (!string.IsNullOrEmpty(workingDir)) psi.WorkingDirectory = workingDir;
            // specify 為 Python（rich）程式：強制 UTF-8 避免框線字元在 cp950 下編碼失敗，並關閉 ANSI 色碼。
            psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
            psi.EnvironmentVariables["PYTHONUTF8"] = "1";
            psi.EnvironmentVariables["NO_COLOR"] = "1";

            var output = new StringBuilder();
            using (var p = new Process { StartInfo = psi })
            {
                p.OutputDataReceived += (s, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
                p.ErrorDataReceived += (s, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
                p.Start();
                p.StandardInput.Close();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                if (!p.WaitForExit((int)timeout.TotalMilliseconds))
                {
                    try { p.Kill(); } catch (InvalidOperationException) { }
                    return new ProcessResult { ExitCode = -1, TimedOut = true, Output = output.ToString() };
                }
                p.WaitForExit(); // 無參數版本才保證非同步輸出事件已全部送達
                lock (output)
                    return new ProcessResult { ExitCode = p.ExitCode, Output = output.ToString() };
            }
        }
    }
}
