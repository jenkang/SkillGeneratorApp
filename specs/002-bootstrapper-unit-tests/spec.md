# Feature Specification: SpecKitBootstrapper 單元測試

**Feature Branch**: `test/補SpecKitBootstrapper單元測試`

**Created**: 2026-12-14

**Status**: Draft

**Input**: User description: "為 SpecKitBootstrapper 的純函式建立單元測試專案：涵蓋專案名稱驗證（ValidateProjectName）、Claude 回應標記解析（TryParseGeneratedInputs）、specify init 參數組合（BuildInitArguments，新版 --integration／舊版 --ai、是否帶 --non-interactive）、指令偵測（DetectCommands，.claude/skills 與 .claude/commands 兩種結構）、交付指令產生（BuildHandoff，步驟順序、# 註解行、缺少步驟的 ⚠ 行、技術棧與 UI 字型大小帶入）、UI 設計提示詞（BuildUiDesignPrompt）。不修改既有行為；不呼叫 Anthropic API、不執行 specify。測試須說明每個行為為何重要。"

## User Scenarios & Testing *(mandatory)*

本功能的「使用者」是維護 SkillGeneratorApp 的開發者（含 Claude Code）。價值在於：修改分頁 3「新專案啟動」相關邏輯時，能在幾秒內知道是否破壞了既有行為，而不必每次手動建立一個新專案、花費 API 費用來驗證。

### User Story 1 - 交付指令與提示詞的回歸保護 (Priority: P1)

開發者修改交付流程（例如調整步驟說明文字、新增步驟），執行測試即可確認：步驟順序正確、每行仍可整行貼上、說明仍在 `#` 註解行、缺少步驟會被警告、技術棧與 UI 字型大小有正確帶入。

**Why this priority**: 交付指令是分頁 3 的最終產出，使用者會逐行貼進 Claude Code；任何一行格式錯誤（例如說明與指令同行）都會讓 Claude Code 收到錯誤參數，且只有在使用者實際開發新專案時才會被發現。

**Independent Test**: 只實作此故事的測試即可執行，並在交付指令格式被改壞時失敗。

**Acceptance Scenarios**:

1. **Given** 七個步驟的指令皆已偵測到，**When** 產生交付指令，**Then** 指令依 constitution → specify → clarify → plan → UI 設計 → tasks → analyze → implement 的順序出現，且不含 ⚠ 警告行。
2. **Given** 某些步驟的指令未偵測到，**When** 產生交付指令，**Then** 該步驟以推測名稱 `/speckit-<步驟>` 出現，且最後有一行 ⚠ 警告列出所有缺少的步驟名稱。
3. **Given** 技術棧為空白，**When** 產生交付指令，**Then** plan 行帶入預設說明文字而非空白；技術棧前後有空白時被去除。
4. **Given** UI 字型大小為 16，**When** 產生交付指令或 UI 設計提示詞，**Then** 內容中的字型大小為 16pt，且不出現預設的 14pt。
5. **Given** 任一字型大小，**When** 產生 UI 設計提示詞，**Then** 結果為單行（不含換行字元）。
6. **Given** 選用步驟（clarify、analyze）與 UI 設計步驟，**When** 產生交付指令，**Then** 其說明位於指令的上一行並以 `#` 開頭，指令行本身不含說明文字。

---

### User Story 2 - 模型回應解析與專案名稱驗證 (Priority: P2)

開發者修改 system prompt 或解析邏輯時，測試能確認：模型回應的兩段內容能被正確切出；格式不符（缺標記、順序顛倒、內容空白、被截斷）時明確回報失敗；不合法的專案名稱被擋下。

**Why this priority**: 解析失敗若被誤判為成功，會把空白或錯置的內容寫進新專案；名稱驗證若放寬，含空白或特殊字元的名稱會成為資料夾名與命令列參數，導致 specify 執行失敗或參數注入。

**Independent Test**: 只實作此故事的測試即可執行，不依賴檔案系統或外部程式。

**Acceptance Scenarios**:

1. **Given** 回應依序含專案原則標記與功能描述標記且兩段皆有內容，**When** 解析，**Then** 回傳成功，兩段內容皆已去除前後空白，且標記之前的文字不被納入。
2. **Given** 回應缺少任一標記、兩標記順序顛倒、任一段內容為空白，或回應本身為空，**When** 解析，**Then** 回傳失敗。
3. **Given** 名稱為空白、以 `.`／`_`／`-` 開頭、含空白、含中文或其他特殊字元，**When** 驗證，**Then** 回傳錯誤訊息。
4. **Given** 名稱只含英數字與 `. _ -` 且以英數字開頭，**When** 驗證，**Then** 回傳「合法」（無錯誤訊息）。

---

### User Story 3 - specify 參數組合與指令偵測的相容性 (Priority: P3)

開發者在 Spec Kit CLI 改版後，測試能確認：新舊版 specify 的說明文字都能組出正確參數；新舊兩種指令安裝結構都能偵測到正確的指令名稱。

**Why this priority**: Spec Kit 版本會持續變動（constitution 原則 V），新版若漏帶 `--non-interactive` 會預設選錯 AI 工具；指令名稱若偵測錯誤，交付指令會整串無法執行。

**Independent Test**: 只實作此故事的測試即可執行；指令偵測使用測試自行建立、測試結束即刪除的暫存資料夾。

**Acceptance Scenarios**:

1. **Given** 說明文字含 `--integration`、`--script`、`--non-interactive`、`--ignore-agent-tools`，**When** 組參數，**Then** 結果含 `--integration claude`、`--script ps`、`--non-interactive`、`--ignore-agent-tools`，不含 `--ai`。
2. **Given** 說明文字只有舊版選項（無 `--integration`、無 `--non-interactive`），**When** 組參數，**Then** 結果使用 `--ai claude` 且不含 `--non-interactive`。
3. **Given** 說明文字為空或缺少，**When** 組參數，**Then** 不發生錯誤，使用舊版 `--ai claude`；專案名稱一律以雙引號包住。
4. **Given** 專案內有新版結構（`.claude/skills/speckit-plan/` 等資料夾），**When** 偵測，**Then** 各步驟對應 `/speckit-plan` 形式。
5. **Given** 專案內有舊版結構（`.claude/commands/speckit.plan.md` 等檔案），**When** 偵測，**Then** 各步驟對應 `/speckit.plan` 形式。
6. **Given** 專案內有名稱相近但不同步驟的指令（例如 `speckit-planning`、`speckit-converge`），**When** 偵測，**Then** 不會被誤配到 plan 或其他步驟。
7. **Given** 專案內沒有 `.claude` 資料夾，**When** 偵測，**Then** 回傳空結果而非錯誤。

---

### Edge Cases

- 模型回應中標記出現在說明文字之後（前面有前言）→ 前言不應被納入任一段。
- 功能描述段之後還有文字 → 全部歸入功能描述（現有行為，測試記錄之）。
- 字型大小為範圍邊界值（6、72）→ 提示詞照常帶入，提示詞本身不做範圍驗證（範圍由 UI 與建立流程把關）。
- 指令偵測時同時存在新舊兩種結構 → 新版結構優先被選用（現有行為，測試記錄之）。
- 偵測比對不分大小寫（例如 `SpecKit-Plan`）→ 仍對應到 plan。

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 專案 MUST 提供一個可獨立執行的自動化測試集，涵蓋 ValidateProjectName、TryParseGeneratedInputs、BuildInitArguments、DetectCommands、BuildHandoff、BuildUiDesignPrompt 六個函式。
- **FR-002**: 每個測試 MUST 以註解或測試名稱說明「此行為為何重要」（對應的使用者影響），不只描述行為本身。
- **FR-003**: 測試 MUST NOT 呼叫 Anthropic API、MUST NOT 執行 specify、git、claude 或任何外部程式。
- **FR-004**: 需要檔案系統的測試 MUST 使用每次測試獨立的暫存資料夾，測試結束後清除，不得讀寫專案本身的 `.claude/`。
- **FR-005**: 本功能 MUST NOT 改變 SpecKitBootstrapper 或任何正式程式碼的既有行為；若為了可測試性需要調整可見性，須不影響執行結果。
- **FR-006**: 測試 MUST 能以單一指令在命令列執行，並以結束碼表示成敗。
- **FR-007**: 主程式的建置 MUST 不受測試專案影響（測試程式碼不得被編進主程式）。
- **FR-008**: 若既有行為被修改，至少一個對應測試 MUST 失敗（以刻意破壞驗證，例如移除 `--non-interactive` 判斷或把說明移到指令同一行）。

### Key Entities

- **測試案例**：一個受測函式 × 一個情境 × 預期結果 × 重要性說明。
- **暫存專案資料夾**：模擬新舊版 Spec Kit 安裝結構，僅供指令偵測測試使用。

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 六個受測函式各至少有一個正向與一個反向（或邊界）測試，User Story 1–3 的每個驗收情境至少對應一個測試。
- **SC-002**: 完整測試集在開發者電腦上 30 秒內跑完，且連續執行 3 次結果一致（無隨機失敗）。
- **SC-003**: 刻意破壞 FR-008 所列的至少 3 種行為，每一種都會讓至少一個測試失敗。
- **SC-004**: 受測類別的純函式部分行覆蓋率達 70% 以上（全域規則門檻）；需外部程式的部分（建立專案、尋找執行檔、執行子行程）不列入。
- **SC-005**: 加入測試後，主程式建置仍為 0 錯誤，VS2019 設計工具仍可開啟主視窗。

## Assumptions

- 測試對象僅限描述中列出的六個函式；CreateProjectAsync、FindOnPath、RunProcess 需要外部程式，不在本次範圍（可於後續以整合測試處理）。
- 測試記錄的是**現有行為**；若撰寫過程中發現疑似缺陷，記錄為待討論項，不在本功能中修正（FR-005）。
- 測試專案與主程式放在同一個方案中，Visual Studio 2019 與命令列皆可執行。
- DetectCommands 需要真實資料夾結構，以暫存資料夾模擬屬於單元測試可接受範圍。
- 目前尚無 CI；「可一鍵執行」以本機命令列為準。
