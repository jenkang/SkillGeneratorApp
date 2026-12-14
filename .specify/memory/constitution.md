# SkillGeneratorApp 專案原則（Constitution）

## Core Principles

### I. 判斷交給模型，確定性交給程式碼
需要理解與生成的工作（反推 SKILL.md、需求轉規格、原則草稿）才呼叫 Claude；路由、驗證、檔案寫入、命令列參數組合、指令名稱偵測一律用程式碼完成。不得為了能用模型完成的事，而把可以由程式判定的邏輯交給 prompt。

### II. API Key 只存在記憶體（NON-NEGOTIABLE）
API Key 來源只有兩個：環境變數 `ANTHROPIC_API_KEY` 或畫面輸入。禁止寫入原始碼、註解、設定檔、log 或任何持久化儲存。錯誤訊息與執行紀錄不得包含 Key。

### III. 設計工具可編輯
`MainForm.Designer.cs` 必須能被 Visual Studio 2019 WinForms 設計工具解析：禁 lambda、物件初始設定式、`var`、`?.`、字串插值；事件一律 `new System.EventHandler(this.具名方法)`。執行期才知道的值在建構子設定。版面一律 14 pt 字型、視窗預設最大化。

### IV. 產出物可直接被下游使用
SKILL.md 以 UTF-8 無 BOM 儲存，含 YAML frontmatter（name/description），不包 ``` 圍欄、繁體中文。交付給 Claude Code 的每一行指令都必須能整行貼上執行，說明放在上一行的 `#` 註解。

### V. 外部工具相容性靠偵測，不靠寫死
`specify` 的參數依 `specify init --help` 動態組合；Spec Kit 指令名稱由掃描 `.claude/skills`、`.claude/commands` 偵測。外部工具缺少時：必要的（specify）明確失敗並說明原因，選用的（git、claude）只警告。

### VI. 範疇最小、失敗要大聲
只做需求內功能，不預先抽象化。任何失敗（API 非 2xx、行程逾時、目標資料夾已存在、輸入驗證不過）都要以 MessageBox 或執行紀錄明確告知，不得靜默略過。

## 技術限制

- 目標框架 .NET Framework 4.8（SDK 風格 csproj），僅支援 Windows；不可使用 .NET Core/5+ 限定 API。
- `ImplicitUsings=disable`、`Nullable=disable`、`LangVersion=latest`。
- 相依只允許 `Newtonsoft.Json 13.0.3`、`System.Net.Http 4.3.4`；新增相依需鎖 exact version 並說明理由。
- 開發環境：Visual Studio 2019 16.11（建置時自動選用 .NET SDK 5.0.416）或 `dotnet build`。
- 所有文件、註解、UI 文字使用繁體中文；識別字使用英文。

## 開發流程

- 新功能走 Spec Kit：`/speckit-specify` → （`/speckit-clarify`）→ `/speckit-plan` → `/speckit-tasks` → （`/speckit-analyze`）→ `/speckit-implement`，規格放 `specs/###-功能名稱/`。
- 小修正（不改變行為範圍的 bug fix、文字調整）可不建 spec，但須更新 `CLAUDE.md` 中受影響的說明。
- 完成前必須實際執行程式走過受影響的 UI 流程；改動 `MainForm.Designer.cs` 後須確認 VS2019 設計工具可開啟。
- 會呼叫付費 API 的驗證，需事先取得使用者同意。

## Governance

本原則優先於其他慣例；`CLAUDE.md` 是日常開發的操作指引，兩者衝突時以本文件為準並同步修正 `CLAUDE.md`。修訂本文件須遞增版本號並記錄修訂日期：原則刪除或改義為 MAJOR，新增原則或章節為 MINOR，文字澄清為 PATCH。

**Version**: 1.0.0 | **Ratified**: 2026-12-14 | **Last Amended**: 2026-12-14
