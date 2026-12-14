# Agent Skill 產生器（SKILL.md Generator）

以 C# WinForms（.NET Framework 4.8）撰寫的桌面工具，透過 Claude AI 產生符合
Anthropic Agent Skill 規格的 `SKILL.md` 文件，包含兩個功能分頁：

1. **需求1：程式碼反轉 SKILL.md**
   貼上或載入既有程式碼檔案 → AI 分析程式碼功能 → 反向產生描述該能力的 `SKILL.md`。

2. **需求2：文字／圖片需求 → SKILL.md**
   輸入需求說明文字，並可選擇附上一張需求相關圖片（流程圖、UI 截圖、手寫需求單等）
   → AI 綜合文字與圖片內容 → 產生對應的 `SKILL.md`。

## 專案結構

```
SkillGeneratorApp/
├── SkillGeneratorApp.csproj   專案檔（SDK 風格，target net48，UseWindowsForms）
├── Program.cs                 進入點
├── MainForm.cs                主視窗 UI 與事件邏輯
├── AnthropicApiClient.cs      Anthropic /v1/messages API 呼叫封裝（含圖片輸入）
├── SkillPrompts.cs            兩種情境使用的 System Prompt 範本
└── README.md
```

## 需求環境

- Windows 作業系統
- Visual Studio 2022（或 dotnet SDK 6.0 以上，內含 net48 targeting pack）
- 已安裝 **.NET Framework 4.8 Developer Pack**
- 可連線至 `https://api.anthropic.com`
- 一組 Anthropic API Key（於程式畫面上方輸入，不會寫入檔案或程式碼）

## 建置與執行方式

### 使用 Visual Studio
1. 用 Visual Studio 開啟 `SkillGeneratorApp.csproj`。
2. 第一次開啟會自動還原 NuGet 套件（`Newtonsoft.Json`）。
3. 按 F5 建置並執行。

### 使用命令列（需已安裝 .NET SDK）
```bash
cd SkillGeneratorApp
dotnet restore
dotnet build -c Release
dotnet bin\Release\net48\SkillGeneratorApp.exe
```

## 使用方式

1. 於畫面上方輸入 **Anthropic API Key**，並選擇要使用的模型。
2. **需求1**分頁：貼上程式碼，或按「選擇程式碼檔案...」載入一或多個檔案，
   按「產生 SKILL.md」，完成後可按「另存為 SKILL.md...」儲存。
3. **需求2**分頁：輸入需求說明文字，並可選擇「載入需求圖片...」附上一張圖片，
   按「產生 SKILL.md」，完成後同樣可另存為檔案。
4. **需求3：新專案啟動（Spec Kit）**分頁（需先安裝 [Spec Kit](https://github.com/github/spec-kit) 的 `specify` CLI）：
   填專案名稱、建立位置、技術棧與需求（可附圖）→ 按「① 產生 Spec Kit 輸入」取得可編輯的
   專案原則草稿與功能描述 → 按「② 建立專案」執行 `specify init` 並寫入輸入文件、CLAUDE.md、
   初始化 git → 按「複製交付指令」，到新專案資料夾開 Claude Code 依序執行。

## 注意事項

- API Key 僅存在於執行階段的記憶體中，關閉程式後不會保留，也不會寫入任何檔案；
  若需要記住 Key，請自行擴充（例如加密後存入使用者設定）。
- 圖片會以 Base64 編碼後隨請求傳送給 Claude API（vision 功能），請留意圖片大小
  與內容是否包含敏感資訊。
- 產生結果的品質取決於輸入的程式碼／需求描述完整度，建議產生後人工複核並調整。
