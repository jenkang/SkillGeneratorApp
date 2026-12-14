# 範例：以 SkillGeneratorApp 本身為需求的完整輸入

> 用途：示範「如果要從零開始用分頁 3 建立 SkillGeneratorApp」，每個欄位該填什麼、草稿修改成什麼樣子才算好。
> 真正的專案原則與規格已導入本專案：`.specify/memory/constitution.md`、`specs/001-baseline-skill-generator/`。

---

## 步驟 1：分頁 3 基本欄位

| 欄位 | 填入值 |
|---|---|
| 專案名稱 | `SkillGeneratorApp` |
| 建立於 | `D:\vs2019` |
| 技術棧 | `C# WinForms，.NET Framework 4.8（SDK 風格 csproj），Newtonsoft.Json 13.0.3，Visual Studio 2019 開發，僅 Windows` |
| UI 字型大小 | `14` |
| 需求圖片 | （選用）手繪的三分頁畫面草圖 |

---

## 步驟 2：需求說明（貼進「需求說明」框）

```text
【專案目的】
我常需要為 Claude Code 撰寫 Agent Skill（SKILL.md），也常需要開新專案並交給 Claude Code 依規格開發。
手寫 SKILL.md 和準備專案文件很花時間，想要一個桌面工具自動產生初稿，我再修改。

【使用者】
只有我自己（單人桌面工具），具備程式背景，會用 Visual Studio 與 Claude Code。

【主要功能】
1. 程式碼反轉：載入一或多個既有程式碼檔，產生描述該能力的 SKILL.md。
2. 需求轉 SKILL.md：輸入需求文字，可附一張圖（流程圖、截圖），產生 SKILL.md。
3. 新專案啟動：輸入專案名稱、技術棧與需求，先由 Claude 產生專案原則草稿與功能描述讓我修改，
   再自動執行 Spec Kit 的 specify init、寫入草稿、建立 CLAUDE.md、git init，
   最後給我一串可逐行貼到 Claude Code 的指令（constitution → specify → clarify → plan → UI 設計 → tasks → analyze → implement）。

【畫面】
單一視窗，上方共用「API 設定」（API Key、模型下拉），下方三個分頁對應三個功能。
每個分頁：左側輸入、下方或右側輸出（可編輯）、產生／存檔按鈕。視窗開啟時最大化，字型 14 pt。

【資料】
不存資料庫。只把產出的 SKILL.md 存到我指定的位置；新專案寫到我指定的資料夾。

【驗收條件】
- 產生的 SKILL.md 以 --- 開頭、含 name 與 description，UTF-8 無 BOM，可直接放進 .claude/skills 使用。
- 新專案建立後，交付指令逐行貼上就能在 Claude Code 執行，不需修改指令名稱。
- 任何錯誤（Key 錯誤、網路、specify 不存在、資料夾已存在）都有清楚訊息，不會沒反應。
- 版面可用 Visual Studio 2019 設計工具開啟修改。

【不做】
- 不儲存 API Key（只放記憶體，可從環境變數 ANTHROPIC_API_KEY 預填）。
- 不做多人共用、帳號、雲端同步。
- 不直接幫我執行 Claude Code 的開發流程，只產生交付指令。

【限制】
- 必須是 .NET Framework 4.8，因為要在公司舊環境執行。
- Spec Kit CLI 版本會變動，參數與指令名稱不能寫死。
```

---

## 步驟 3：① 產生後，草稿該怎麼修改

### 專案原則草稿——修改重點

模型初稿常見問題與修正方式：

| 初稿常見寫法 | 修改為 | 原因 |
|---|---|---|
| 「應妥善保護 API Key」 | 「API Key 只存在記憶體，禁止寫入原始碼、註解、設定檔、log（不可妥協）」 | 原則要能被檢查，「妥善」無法檢查 |
| 「採用 MVVM／分層架構」 | 刪除 | 單人小工具，過度設計；違反範疇最小 |
| 「需達 80% 測試覆蓋率」 | 「純函式邏輯（驗證、解析、參數組合）優先補單元測試」 | 符合現況，可逐步達成 |
| （沒提到） | 補「Designer.cs 須可被 VS2019 設計工具解析」 | 這是本專案特有、容易被破壞的約束 |
| （沒提到） | 補「外部工具相容性靠偵測，不靠寫死」 | 對應【限制】中 Spec Kit 版本變動 |

修改完成的版本即本專案的 [constitution.md](../../.specify/memory/constitution.md)。

### 功能描述——修改重點

- 把「待確認事項」逐條回答後併入本文，例如：
  - 問：「SKILL.md 存檔編碼？」→ 答：「UTF-8 無 BOM」。
  - 問：「新專案資料夾已存在怎麼辦？」→ 答：「拒絕建立，不覆寫」。
  - 問：「圖片大小上限？」→ 答：「這一版不檢查，由 API 回錯誤」（明確列為已知限制，而非留白）。
- 驗收條件保留可檢查的句子（見上方【驗收條件】）。

修改完成並經 `/speckit-specify` 整理後的版本即 [spec.md](../../specs/001-baseline-skill-generator/spec.md)。

---

## 步驟 4：② 建立專案後產生的交付指令（示意）

實際內容以程式產生為準；以下為本範例的樣子：

```text
# 於終端機執行：
cd "D:\vs2019\SkillGeneratorApp"
claude

# 進入 Claude Code 後依序執行（每步完成並人工確認產出後再進下一步）：
/speckit-constitution 依 docs/spec-kit-input/constitution-draft.md 建立專案原則
/speckit-specify 依 docs/spec-kit-input/feature-description.md 撰寫功能規格

# （選用）釐清規格模糊處，建議在 plan 前執行：
/speckit-clarify
/speckit-plan 技術棧：C# WinForms，.NET Framework 4.8（SDK 風格 csproj），Newtonsoft.Json 13.0.3，Visual Studio 2019 開發，僅 Windows

# （有使用者介面的專案）UI 設計：產出基本 UI 線框，經人工確認後再拆任務：
請依 specs/ 下最新功能的 spec.md 與 plan.md 產出基本 UI 線框：每個主要畫面一個靜態 HTML 檔存於 docs/ui/（……基本字型大小 14pt……），並請我確認
/speckit-tasks 若有 docs/ui/，每個畫面須有對應任務，畫面結構以線框為準
# （選用）檢查 spec／plan／tasks 一致性，建議在 implement 前執行：
/speckit-analyze 若有 docs/ui/，一併檢查畫面與 spec／tasks 是否一致
/speckit-implement
```

（UI 設計那行實際上是完整的一整行，這裡以「……」省略中間文字。）
