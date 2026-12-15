using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace SkillGeneratorApp.Tests
{
    /// <summary>
    /// SpecKitBootstrapper 純函式的單元測試（specs/002-bootstrapper-unit-tests）。
    /// 鎖定的是現有契約（contracts/bootstrapper-pure-functions.md），不呼叫 API、不執行外部程式。
    /// 慣例：每個測試上方以「為何重要」說明此行為壞掉時使用者會遇到什麼問題。
    /// </summary>
    public class SpecKitBootstrapperTests : IDisposable
    {
        private readonly string _tempDir;

        public SpecKitBootstrapperTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "sga-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true);
            }
            catch (IOException)
            {
                // 清除失敗不應讓測試結果被掩蓋；殘留由 quickstart V7 檢查。
            }
        }

        private void MakeSkillDir(string name)
        {
            Directory.CreateDirectory(Path.Combine(_tempDir, ".claude", "skills", name));
        }

        private void MakeCommandFile(string fileName)
        {
            string dir = Path.Combine(_tempDir, ".claude", "commands");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, fileName), "x");
        }

        private static Dictionary<string, string> AllSteps()
        {
            return SpecKitBootstrapper.WorkflowSteps.ToDictionary(s => s, s => "/speckit-" + s);
        }

        private static string[] Lines(string text)
        {
            return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }

        // 為何重要：確認測試管線本身可用；若連這個都失敗，其他測試的結果都不可信。
        [Fact]
        public void Smoke_WorkflowSteps_有七個步驟()
        {
            Assert.Equal(7, SpecKitBootstrapper.WorkflowSteps.Length);
        }

        #region BuildUiDesignPrompt（US1）

        // 為何重要：使用者是「整行貼上」到 Claude Code；提示詞一旦含換行，貼上時會被拆成多次送出，後半段變成無意義的指令。
        [Theory]
        [InlineData(6)]
        [InlineData(14)]
        [InlineData(72)]
        public void BuildUiDesignPrompt_任何字型大小_皆為單行(int pt)
        {
            string prompt = SpecKitBootstrapper.BuildUiDesignPrompt(pt);

            Assert.DoesNotContain("\r", prompt);
            Assert.DoesNotContain("\n", prompt);
        }

        // 為何重要：使用者在第 3 頁設定的字型大小必須同時進入線框 CSS 與 UI 基準，否則線框與實作畫面字型不一致，欄位設了等於沒設。
        [Fact]
        public void BuildUiDesignPrompt_字型16_寫入CSS與UI基準且不殘留預設14()
        {
            string prompt = SpecKitBootstrapper.BuildUiDesignPrompt(16);

            Assert.Contains("body { font-size: 16pt }", prompt);
            Assert.Contains("基本字型 16pt", prompt);
            Assert.DoesNotContain("14pt", prompt);
        }

        // 為何重要：這些是後續步驟依賴的約定——線框放 docs/ui/（tasks、analyze 會去找）、plan.md 要連結、且須停下讓人確認再拆任務。
        [Fact]
        public void BuildUiDesignPrompt_含輸出位置_plan連結與人工確認要求()
        {
            string prompt = SpecKitBootstrapper.BuildUiDesignPrompt(14);

            Assert.Contains("docs/ui/", prompt);
            Assert.Contains("plan.md", prompt);
            Assert.EndsWith("並請我確認", prompt);
        }

        #endregion

        #region BuildHandoff（US1）

        // 為何重要：Spec Kit 各步驟依賴前一步的產出（plan 要讀 spec、tasks 要讀 plan 與線框），順序錯了 Claude Code 會找不到輸入檔而失敗。
        [Fact]
        public void BuildHandoff_七步齊全_依規定順序出現且無警告()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), "C# WinForms", 14);
            string[] lines = Lines(handoff);

            int Index(Func<string, bool> pred) => Array.FindIndex(lines, l => pred(l));
            int constitution = Index(l => l.StartsWith("/speckit-constitution "));
            int specify = Index(l => l.StartsWith("/speckit-specify "));
            int clarify = Index(l => l == "/speckit-clarify");
            int plan = Index(l => l.StartsWith("/speckit-plan "));
            int ui = Index(l => l == SpecKitBootstrapper.BuildUiDesignPrompt(14));
            int tasks = Index(l => l.StartsWith("/speckit-tasks "));
            int analyze = Index(l => l.StartsWith("/speckit-analyze "));
            int implement = Index(l => l == "/speckit-implement");

            int[] order = { constitution, specify, clarify, plan, ui, tasks, analyze, implement };
            Assert.DoesNotContain(-1, order);
            Assert.Equal(order.OrderBy(i => i).ToArray(), order);
            Assert.DoesNotContain("⚠", handoff);
        }

        // 為何重要：specify 版本不同時指令名稱可能變；偵測不到時仍要給可嘗試的名稱，並明確警告是哪些步驟，否則使用者會在貼上後才發現指令不存在。
        [Fact]
        public void BuildHandoff_缺少步驟_用推測名稱並在最後列出缺少的步驟()
        {
            var commands = new Dictionary<string, string>
            {
                { "constitution", "/speckit.constitution" },
                { "specify", "/speckit.specify" },
                { "plan", "/speckit.plan" },
                { "tasks", "/speckit.tasks" },
                { "implement", "/speckit.implement" },
            };

            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", commands, "x", 14);
            string[] lines = Lines(handoff.TrimEnd());

            Assert.Contains("/speckit.plan 技術棧：x", lines);
            Assert.Contains("/speckit-clarify", lines);
            Assert.Contains(lines, l => l.StartsWith("/speckit-analyze "));
            string last = lines.Last();
            Assert.StartsWith("# ⚠", last);
            Assert.EndsWith("clarify, analyze", last);
        }

        // 為何重要：完全偵測不到（例如 specify 安裝失敗一半）時，警告必須列出全部步驟，不能因字典為空而漏報。
        [Fact]
        public void BuildHandoff_空字典_警告列出全部七個步驟()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", new Dictionary<string, string>(), "x", 14);
            string last = Lines(handoff.TrimEnd()).Last();

            Assert.EndsWith(string.Join(", ", SpecKitBootstrapper.WorkflowSteps), last);
        }

        // 為何重要：plan 行若出現「技術棧：」後面空白，Claude 會自行亂選技術棧；預設文字明確要求依 constitution 選擇。
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void BuildHandoff_技術棧空白_plan行帶預設說明(string techStack)
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), techStack, 14);

            Assert.Contains("/speckit-plan 技術棧：依 constitution 與規格選擇合適技術棧", Lines(handoff));
        }

        // 為何重要：使用者從欄位複製技術棧常帶前後空白；未 Trim 會讓整行貼上時多出空白參數，或在行尾留下不可見字元。
        [Fact]
        public void BuildHandoff_技術棧前後空白_被去除()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), "  C# WinForms  ", 14);

            Assert.Contains("/speckit-plan 技術棧：C# WinForms", Lines(handoff));
        }

        // 為何重要：交付指令中的 UI 步驟必須使用使用者設定的字型，而非寫死的預設值。
        [Fact]
        public void BuildHandoff_字型16_UI提示詞行使用16pt()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), "x", 16);

            Assert.Contains(SpecKitBootstrapper.BuildUiDesignPrompt(16), Lines(handoff));
            Assert.DoesNotContain("14pt", handoff);
        }

        // 為何重要：說明若與指令同行，整行貼上時說明會被當成指令參數送給 Claude Code（例如 clarify 收到一段中文參數），造成錯誤行為。
        [Fact]
        public void BuildHandoff_選用與UI步驟_說明位於上一行的井號註解()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), "x", 14);
            string[] lines = Lines(handoff);

            int clarify = Array.IndexOf(lines, "/speckit-clarify");
            int ui = Array.IndexOf(lines, SpecKitBootstrapper.BuildUiDesignPrompt(14));
            int analyze = Array.FindIndex(lines, l => l.StartsWith("/speckit-analyze "));

            Assert.True(clarify > 0, "clarify 指令行須單獨成行、不含說明");
            Assert.StartsWith("#", lines[clarify - 1]);
            Assert.StartsWith("#", lines[ui - 1]);
            Assert.StartsWith("#", lines[analyze - 1]);
        }

        // 為何重要：每一行都可能被單獨貼上；行首空白或殘留 \r 會讓 Claude Code 無法辨識斜線指令。
        [Fact]
        public void BuildHandoff_每行無殘留換行符且指令行不以空白開頭()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\p\Demo", AllSteps(), "x", 14);

            foreach (string line in Lines(handoff))
            {
                Assert.DoesNotContain("\r", line);
                Assert.False(line.StartsWith(" "), "行首不可有空白：" + line);
            }
        }

        // 為何重要：專案路徑常含空白（例如 D:\My Projects），cd 未加引號會切到錯誤目錄，後續所有指令都在錯的地方執行。
        [Fact]
        public void BuildHandoff_cd行以雙引號包住含空白的路徑()
        {
            string handoff = SpecKitBootstrapper.BuildHandoff(@"D:\My Projects\Demo", AllSteps(), "x", 14);

            Assert.Contains("cd \"D:\\My Projects\\Demo\"", Lines(handoff));
        }

        #endregion

        #region TryParseGeneratedInputs（US2）

        // 為何重要：這是把模型回應寫進新專案前的唯一切分點；切錯會把功能描述寫進專案原則（或反之），之後整個 Spec Kit 流程都建立在錯誤輸入上。
        [Fact]
        public void TryParse_正常回應_切出兩段並去除空白且捨棄前言()
        {
            string text = "以下是結果：\n<<<CONSTITUTION>>>\n  原則內容  \n<<<FEATURE>>>\n  功能內容\n  ";

            bool ok = SpecKitBootstrapper.TryParseGeneratedInputs(text, out string constitution, out string feature);

            Assert.True(ok);
            Assert.Equal("原則內容", constitution);
            Assert.Equal("功能內容", feature);
        }

        // 為何重要：記錄現有行為——FEATURE 之後的所有文字都屬於功能描述；若日後改成截斷，需有意識地更新此測試。
        [Fact]
        public void TryParse_功能段之後還有文字_全部歸入功能描述()
        {
            string text = "<<<CONSTITUTION>>>A<<<FEATURE>>>B\n補充說明";

            SpecKitBootstrapper.TryParseGeneratedInputs(text, out _, out string feature);

            Assert.Equal("B\n補充說明", feature);
        }

        // 為何重要：格式不符（模型沒照做、輸出被截斷）時必須回報失敗，讓 UI 顯示原始回應；誤判成功會把空白或錯置內容寫進新專案。
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("只有一般文字")]
        [InlineData("<<<CONSTITUTION>>>A")]
        [InlineData("<<<FEATURE>>>B")]
        [InlineData("<<<CONSTITUTION>>>   <<<FEATURE>>>B")]
        [InlineData("<<<CONSTITUTION>>>A<<<FEATURE>>>   ")]
        public void TryParse_格式不符或內容空白_回傳失敗(string text)
        {
            Assert.False(SpecKitBootstrapper.TryParseGeneratedInputs(text, out _, out _));
        }

        // 為何重要：標記順序顛倒時若不擋，Substring 會算出負長度而拋例外（GUI 直接當掉）或切出錯置內容。
        [Fact]
        public void TryParse_標記順序顛倒_回傳失敗且輸出為null()
        {
            bool ok = SpecKitBootstrapper.TryParseGeneratedInputs("<<<FEATURE>>>B<<<CONSTITUTION>>>A", out string c, out string f);

            Assert.False(ok);
            Assert.Null(c);
            Assert.Null(f);
        }

        #endregion

        #region ValidateProjectName（US2）

        // 為何重要：合法名稱被誤擋，使用者就無法建立專案。
        [Theory]
        [InlineData("MyApp")]
        [InlineData("a")]
        [InlineData("App.Core")]
        [InlineData("my_app-2")]
        [InlineData("9lives")]
        public void ValidateProjectName_合法名稱_回傳null(string name)
        {
            Assert.Null(SpecKitBootstrapper.ValidateProjectName(name));
        }

        // 為何重要：空白名稱會讓 specify 在上層資料夾本身初始化，污染使用者的資料夾。
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidateProjectName_空白_回傳不可空白訊息(string name)
        {
            Assert.Equal("專案名稱不可空白。", SpecKitBootstrapper.ValidateProjectName(name));
        }

        // 為何重要：名稱會成為資料夾名與命令列參數；空白、引號、分號、斜線可能拆開參數、跳出目錄或注入額外指令，開頭符號則會被 CLI 當成選項。
        [Theory]
        [InlineData(".app")]
        [InlineData("_app")]
        [InlineData("-app")]
        [InlineData("my app")]
        [InlineData("專案")]
        [InlineData("a/b")]
        [InlineData("a;b")]
        [InlineData("a\"b")]
        public void ValidateProjectName_不合法字元或開頭_回傳字元規則訊息(string name)
        {
            Assert.Equal("專案名稱只能使用英數字與 . _ -，且須以英數字開頭。", SpecKitBootstrapper.ValidateProjectName(name));
        }

        #endregion

        #region BuildInitArguments（US3）

        private const string NewHelp = "Options: --integration TEXT --script TEXT --here --non-interactive --ignore-agent-tools";
        private const string OldHelp = "Options: --ai TEXT --script TEXT --here --ignore-agent-tools";

        // 為何重要：新版 specify 若沒帶 --non-interactive 會預設選 Copilot，建出的專案沒有 Claude 指令，整份交付指令失效。
        [Fact]
        public void BuildInitArguments_新版help_使用integration並帶齊所有支援選項()
        {
            string args = SpecKitBootstrapper.BuildInitArguments("Demo", NewHelp);

            Assert.Equal("init \"Demo\" --integration claude --script ps --non-interactive --ignore-agent-tools", args);
        }

        // 為何重要：舊版 specify 不認得 --integration／--non-interactive，帶了會直接報錯，必須退回 --ai 且不加新版選項。
        [Fact]
        public void BuildInitArguments_舊版help_使用ai且不帶non_interactive()
        {
            string args = SpecKitBootstrapper.BuildInitArguments("Demo", OldHelp);

            Assert.Contains(" --ai claude", args);
            Assert.DoesNotContain("--integration", args);
            Assert.DoesNotContain("--non-interactive", args);
        }

        // 為何重要：取得 help 失敗時（逾時、輸出空白）不能讓建立流程當掉，要退回最保守的舊版參數。
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void BuildInitArguments_help缺少_不拋例外並用ai(string help)
        {
            string args = SpecKitBootstrapper.BuildInitArguments("Demo", help);

            Assert.Equal("init \"Demo\" --ai claude", args);
        }

        // 為何重要：名稱以引號包住，才不會被命令列拆成多個參數（雙重保護，名稱驗證之外的最後一道防線）。
        [Fact]
        public void BuildInitArguments_專案名稱以雙引號包住()
        {
            Assert.StartsWith("init \"App.Core\" ", SpecKitBootstrapper.BuildInitArguments("App.Core", NewHelp));
        }

        #endregion

        #region DetectCommands（US3）

        // 為何重要：新版 specify 把指令裝成 .claude/skills/speckit-*；偵測不到就會整份交付指令都是推測名稱並跳警告。
        [Fact]
        public void DetectCommands_新版skills結構_七步皆對應連字號形式()
        {
            foreach (string step in SpecKitBootstrapper.WorkflowSteps) MakeSkillDir("speckit-" + step);

            var result = SpecKitBootstrapper.DetectCommands(_tempDir);

            Assert.Equal(7, result.Count);
            Assert.Equal("/speckit-plan", result["plan"]);
        }

        // 為何重要：舊版 specify 裝的是 .claude/commands/speckit.plan.md，指令形式為 /speckit.plan；寫成連字號會在 Claude Code 中找不到。
        [Fact]
        public void DetectCommands_舊版commands結構_對應點號形式()
        {
            foreach (string step in SpecKitBootstrapper.WorkflowSteps) MakeCommandFile("speckit." + step + ".md");

            var result = SpecKitBootstrapper.DetectCommands(_tempDir);

            Assert.Equal(7, result.Count);
            Assert.Equal("/speckit.plan", result["plan"]);
        }

        // 為何重要：specify 失敗或使用者選錯資料夾時，偵測不可拋例外，要讓交付指令以推測名稱＋警告呈現。
        [Fact]
        public void DetectCommands_沒有claude資料夾_回傳空字典()
        {
            Assert.Empty(SpecKitBootstrapper.DetectCommands(_tempDir));
        }

        // 為何重要：新版多了 speckit-checklist、speckit-converge 等指令；若用「包含」比對，plan 可能配到 speckit-planning，交付指令就會執行錯的步驟。
        [Fact]
        public void DetectCommands_名稱相近的其他指令_不被誤配()
        {
            MakeSkillDir("speckit-planning");
            MakeSkillDir("speckit-converge");
            MakeSkillDir("speckit-checklist");

            Assert.Empty(SpecKitBootstrapper.DetectCommands(_tempDir));
        }

        // 為何重要：指令名稱大小寫可能因版本或平台不同，比對須不分大小寫，且回傳實際名稱（使用者要貼的是真實存在的指令）。
        [Fact]
        public void DetectCommands_大小寫不同_仍對應並保留原名()
        {
            MakeSkillDir("SpecKit-Plan");

            Assert.Equal("/SpecKit-Plan", SpecKitBootstrapper.DetectCommands(_tempDir)["plan"]);
        }

        // 為何重要：記錄現有行為——新舊結構並存（升級過的專案）時以新版 skills 為準，因新版才是目前安裝、會被維護的指令。
        [Fact]
        public void DetectCommands_新舊結構並存_優先使用新版()
        {
            MakeSkillDir("speckit-plan");
            MakeCommandFile("speckit.plan.md");

            Assert.Equal("/speckit-plan", SpecKitBootstrapper.DetectCommands(_tempDir)["plan"]);
        }

        // 為何重要：commands 資料夾內的非 .md 檔（備份、說明圖）不是指令，被當成指令會產生無法執行的交付行。
        [Fact]
        public void DetectCommands_commands下非md檔_被忽略()
        {
            MakeCommandFile("speckit.plan.txt");

            Assert.Empty(SpecKitBootstrapper.DetectCommands(_tempDir));
        }

        #endregion

        #region 上版腳本（GetShipScriptTemplate / WriteShipScript）

        // 為何重要：內嵌資源一旦因 csproj 設定被拿掉，新專案就拿不到上版腳本；要在建置後立刻發現，而非使用者建專案時才發現。
        [Fact]
        public void GetShipScriptTemplate_內嵌資源存在且含關鍵防護()
        {
            string script = SpecKitBootstrapper.GetShipScriptTemplate();

            Assert.Contains("param(", script);
            Assert.Contains("feat|fix|chore|docs|test|refactor", script);   // commit 格式檢查
            Assert.Contains("Designer\\.cs", script);                        // 設計工具誤存檔防護
            Assert.Contains("'sk-' + 'ant-", script);                         // 機密掃描（拆開寫避免掃到自己）
            Assert.Contains("core.quotepath=false", script);                  // 中文檔名才掃得到
            Assert.Contains("Squash and merge", script);
        }

        // 為何重要：範本會複製到任意新專案；殘留本專案的 .sln／測試路徑會讓別的專案一跑就建置失敗。
        [Fact]
        public void GetShipScriptTemplate_不含本專案專屬路徑()
        {
            string script = SpecKitBootstrapper.GetShipScriptTemplate();

            Assert.DoesNotContain("SkillGeneratorApp.sln", script);
            Assert.DoesNotContain("SkillGeneratorApp.Tests", script);
            Assert.DoesNotContain("MainForm", script);
        }

        // 為何重要：Windows PowerShell 5.1 讀無 BOM 的 UTF-8 檔會當成 Big5，中文訊息與規則全變亂碼，腳本行為也會跟著錯。
        [Fact]
        public void WriteShipScript_以含BOM的UTF8寫入專案根目錄()
        {
            Assert.True(SpecKitBootstrapper.WriteShipScript(_tempDir));

            byte[] bytes = File.ReadAllBytes(Path.Combine(_tempDir, SpecKitBootstrapper.ShipScriptFileName));
            Assert.True(bytes.Length > 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, "缺少 UTF-8 BOM");
            Assert.Equal(SpecKitBootstrapper.GetShipScriptTemplate(),
                File.ReadAllText(Path.Combine(_tempDir, SpecKitBootstrapper.ShipScriptFileName)));
        }

        // 為何重要：使用者可能已改過自己的上版腳本，重新寫入會無聲蓋掉他的修改。
        [Fact]
        public void WriteShipScript_檔案已存在時不覆寫()
        {
            string path = Path.Combine(_tempDir, SpecKitBootstrapper.ShipScriptFileName);
            File.WriteAllText(path, "使用者自訂");

            Assert.False(SpecKitBootstrapper.WriteShipScript(_tempDir));
            Assert.Equal("使用者自訂", File.ReadAllText(path));
        }

        #endregion
    }
}
