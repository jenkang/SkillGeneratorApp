# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 技術架構

C# WinForms 桌面工具（.NET Framework 4.8，SDK 風格 csproj），呼叫 Anthropic `/v1/messages` API 產生 Agent Skill 規格的 `SKILL.md`，並可用 Spec Kit 建立新專案骨架。三個分頁：

1. **程式碼反轉**：載入／貼上程式碼 → 反推 SKILL.md
2. **文字／圖片需求**：需求文字 + 選擇性一張圖片（Base64 vision）→ SKILL.md
3. **新專案啟動（Spec Kit）**：需求 → Claude 產生「專案原則草稿」與「功能描述」（以 `<<<CONSTITUTION>>>`／`<<<FEATURE>>>` 標記分段，標記常數在 `SpecKitBootstrapper`，須與 `SkillPrompts.ProjectBootstrapSystemPrompt` 一致）→ `SpecKitBootstrapper.CreateProjectAsync` 執行 `specify init`、寫入 `docs/spec-kit-input/*.md`、CLAUDE.md、`git init` → 產生交付給 Claude Code 的指令。
   - `specify` 參數依 `specify init --help` 內容動態組合（新版 `--integration`／舊版 `--ai`，必帶 `--non-interactive` 否則預設選 Copilot）。
   - 交付指令名稱由掃描 `.claude/skills`（新版，`/speckit-plan`）與 `.claude/commands`（舊版，`/speckit.plan`）偵測，勿寫死。
   - 交付流程：constitution → specify →（clarify）→ plan → **UI 設計**（Spec Kit 無此指令，為 `SpecKitBootstrapper.BuildUiDesignPrompt(uiFontSizePt)` 產生的單行提示詞，產出 `docs/ui/`；字型大小來自第 3 頁「UI 字型大小」欄位，預設／範圍常數 `DefaultUiFontSizePt`／`Min`／`Max` 在同類別）→ tasks →（analyze）→ implement。交付指令每行須可整行貼上，說明一律放上一行的 `#` 註解。

資料流：
- `MainForm.Designer.cs` + `MainForm.cs`：版面全部在 `InitializeComponent()`（VS2019 設計工具可直接開啟、拖拉編輯）；`MainForm.cs` 只放事件處理與執行期狀態，建構子在 `InitializeComponent()` 之後設定執行期值（API Key 環境變數、模型預設選項）。分頁 1、2 的產生按鈕走共用的 `RunGenerationAsync(systemPrompt, userText, image, outputBox, generateButton, saveButton, statusLabel)`，負責按鈕狀態、錯誤 MessageBox 與輸出顯示。
- `SkillPrompts.cs`：三個 system prompt 常數（`CodeReverseSystemPrompt`、`RequirementToSkillSystemPrompt`、`ProjectBootstrapSystemPrompt`）。改輸出格式／段落結構改這裡，不動 UI。
- `AnthropicApiClient.cs`：每次呼叫新建 `HttpClient`（timeout 5 分鐘），`anthropic-version: 2023-06-01`，`max_tokens` 預設 4000；回應只串接 `type == "text"` 區塊；非 2xx 拋 `ApplicationException`（訊息取自 `error.message`）。

相依：`Newtonsoft.Json 13.0.3`、`System.Net.Http 4.3.4`（net48 用）。

## 啟動 & 測試

```bash
dotnet build SkillGeneratorApp.sln -c Release      # 根目錄同時有 .sln 與 .csproj，須指定
bin/Release/net48/SkillGeneratorApp.exe
dotnet test tests/SkillGeneratorApp.Tests/SkillGeneratorApp.Tests.csproj
dotnet test tests/SkillGeneratorApp.Tests/SkillGeneratorApp.Tests.csproj --filter "FullyQualifiedName~BuildHandoff"   # 單一函式
```

或 Visual Studio 開 `SkillGeneratorApp.sln` 按 F5；測試在「測試總管」執行（VS2019 已驗證可跑）。

- 需安裝 .NET Framework 4.8 Developer Pack；僅能在 Windows 執行。
- API Key：啟動時預填環境變數 `ANTHROPIC_API_KEY`，否則於畫面上方輸入（僅存記憶體）。
- 單元測試（xUnit，net48）只涵蓋 `SpecKitBootstrapper` 純函式，檔名依全域規則為 `SpecKitBootstrapper.test.cs`，每個測試上方須有 `// 為何重要：` 註解；UI、`AnthropicApiClient`、`CreateProjectAsync` 仍只能手動驗證。無 lint 設定。
- 主程式 csproj 在 repo 根目錄，以 `Compile/EmbeddedResource/None Remove="tests\**"` 排除測試；新增子資料夾放 `.cs` 時要留意會被編進主程式。
- git repo 於 2026-12-14 建立（主分支 `main`），`.gitignore` 排除 `bin/`、`obj/`、`.vs/`、`*.user`、`.claude/checkpoints/`、`.env`。
- 分頁 3 另需 PATH 上有 `specify`（Spec Kit CLI），`git`／`claude` 缺少時僅警告。

## 核心設計約束

- 目標框架是 **net48**，不可用 .NET Core/5+ 限定 API（例如 `Application.SetHighDpiMode`）；High DPI 由 `app.manifest` 的 `dpiAware` 宣告。
- csproj 設 `ImplicitUsings=disable`、`Nullable=disable`：新檔須自行寫 `using`，勿加 `?` 可空註記。
- 模型清單寫死在 `MainForm.Designer.cs` 的 `cmbModel.Items`，新增／更換模型改此處。
- 主視窗預設最大化（`WindowState = Maximized`），全部控制項字型統一 14 pt（字型家族／粗體各自保留）；新增控制項須沿用 14 pt，群組框用 AutoSize 避免大字被裁切。
- 產出的 SKILL.md 以 UTF-8 **無 BOM** 儲存（`SaveMarkdown`），維持此行為以免 frontmatter 解析失敗。
- System prompt 要求模型輸出「純 Markdown、不包 ``` 圍欄、含 YAML frontmatter（name/description）、繁體中文」；修改 prompt 時保留這些規則。

## 禁止操作

- 禁止把 API Key 寫入原始碼、註解、設定檔或任何持久化儲存（README 承諾 Key 只存在記憶體）。

## 脆弱區域

- `MainForm.Designer.cs` 須維持設計工具可解析：禁 lambda、物件初始設定式 `new X { }`、`var`、`?.`、字串插值；事件一律 `new EventHandler(this.具名方法)`。執行期才知道的值放建構子，不放 InitializeComponent。`numUiFontSize` 的 6／72／14 是字面值，須與 `SpecKitBootstrapper.Min/Max/DefaultUiFontSizePt` 同步。
- 每個 `TableLayoutPanel` 的 `RowStyles`／`ColumnStyles` 數量須等於 `RowCount`／`ColumnCount`：執行期缺樣式會當 AutoSize，但 VS2019 設計工具存檔時會把缺的列補成 `Absolute 20F`，14 pt 文字被裁切（2026-12-15 因 `tlpApiSettings`／`tlpBootstrapInfo`／`tlpBootstrapDrafts` 缺列樣式而跑版兩次）。設計工具存檔後須實跑確認畫面；跑版時以 `git diff MainForm.Designer.cs` 檢查後 `git restore` 還原。`上版.ps1` 預設擋下此檔的變動（刻意改版面加 `-AllowDesigner`）。
- `Templates\上版.ps1` 是新專案用的通用上版腳本，以 `LogicalName=SkillGeneratorApp.Templates.ship.ps1` 內嵌，`CreateProjectAsync` 以 UTF-8 **含 BOM** 寫入（PowerShell 5.1 需要）；根目錄 `上版.ps1` 是本專案專用版，兩者的防護邏輯修改時須同步。腳本內勿寫出完整金鑰前綴字面值（拆成 `'sk-' + 'ant-'`），否則會擋到自己。
- `GetImageMediaType` 未知副檔名一律回 `image/png`；圖片無大小檢查，過大圖片會直接送 API 被拒。
- README 只寫「於畫面上方輸入 Key」，未提程式會預填 `ANTHROPIC_API_KEY` 環境變數，以程式為準。

## 文件目錄規範

本專案已導入 Spec Kit（2026-12-14，`specify init --here`），新功能走 `/speckit-specify` → `/speckit-plan` → `/speckit-tasks` → `/speckit-implement`。

- `.specify/memory/constitution.md`：專案原則，優先於本檔；兩者衝突時修正本檔。
- `.specify/templates/`、`scripts/`、`workflows/`：Spec Kit 產生，勿手改（升級 specify 會覆蓋）。
- `.specify/feature.json`：目前功能資料夾指標，由 `/speckit-specify` 自動更新。
- `specs/001-baseline-skill-generator/`：既有功能的現況規格與技術債清單（TD-1～6），改既有行為前先對照。
- `specs/###-名稱/`：新功能規格，編號遞增。
- `docs/使用手冊.md`：終端使用者操作說明；UI 文字或流程改動時同步更新。
- `docs/導入SpecKit步驟.md`、`docs/範例/`：既有專案導入流程與分頁 3 輸入範例。
