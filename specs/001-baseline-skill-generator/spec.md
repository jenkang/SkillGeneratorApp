# Feature Specification: SkillGeneratorApp 現況基準（Baseline）

**Feature Branch**: `001-baseline-skill-generator`

**Created**: 2026-12-14

**Status**: Implemented（由既有程式碼反推，作為後續功能的基準）

**Input**: 既有程式碼反推（`MainForm.cs`、`MainForm.Designer.cs`、`AnthropicApiClient.cs`、`SkillPrompts.cs`、`SpecKitBootstrapper.cs`）

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 由現有程式碼反推 SKILL.md (Priority: P1)

開發者手上有一段已寫好的程式（腳本、工具函式），想把它包成 Claude 的 Agent Skill。開發者貼上或載入程式碼，取得一份描述該能力的 SKILL.md，修改後存檔。

**Why this priority**: 這是本工具最初的核心用途，單獨存在即可交付價值。

**Independent Test**: 載入一個 `.py` 檔 → 按「產生 SKILL.md」→ 輸出框出現含 frontmatter 的 Markdown → 另存後用文字編輯器確認無 BOM。

**Acceptance Scenarios**:

1. **Given** 已填 API Key 並選好模型，**When** 載入一或多個程式碼檔後按「產生 SKILL.md」，**Then** 輸出框顯示以 `---` 開頭、含 `name`／`description` 的 Markdown，「另存為」按鈕變可用。
2. **Given** 輸出框有內容，**When** 使用者修改內容後按「另存為 SKILL.md...」，**Then** 存下的是修改後的內容，編碼 UTF-8 無 BOM。
3. **Given** API Key 空白或程式碼空白，**When** 按「產生」，**Then** 以 MessageBox 提示，不呼叫 API。

---

### User Story 2 - 由文字／圖片需求產生 SKILL.md (Priority: P2)

使用者只有需求描述（可能附流程圖、截圖或手寫需求單），想直接得到一份 SKILL.md 規格。

**Why this priority**: 補足「還沒有程式碼」的情境，與 Story 1 互相獨立。

**Independent Test**: 輸入一段需求並載入一張 PNG → 產生 → 輸出內容有反映圖片中的資訊。

**Acceptance Scenarios**:

1. **Given** 已輸入需求文字，**When** 不附圖按「產生」，**Then** 產出 SKILL.md。
2. **Given** 已載入圖片，**When** 按「清除圖片」，**Then** 預覽清空，下次產生不再附圖。
3. **Given** API 回傳非 2xx，**When** 產生失敗，**Then** MessageBox 顯示 API 的 `error.message`，按鈕恢復可用。

---

### User Story 3 - 以 Spec Kit 建立新專案並交付 Claude Code (Priority: P3)

使用者要開一個新專案，希望一次建好 Spec Kit 骨架、專案原則草稿、功能描述、CLAUDE.md 與 git，再取得可逐行貼到 Claude Code 的交付指令。

**Why this priority**: 延伸用途，依賴外部工具 `specify`。

**Independent Test**: 填專案名稱／位置／技術棧／需求 → ① 產生 → 編修草稿 → ② 建立專案 → 新資料夾含 `.specify/`、`.claude/skills/speckit-*`、`docs/spec-kit-input/*.md`、`CLAUDE.md`、`.git/`，執行紀錄出現交付指令。

**Acceptance Scenarios**:

1. **Given** PATH 上沒有 `specify`，**When** 按「檢查環境」或「② 建立專案」，**Then** 明確顯示缺少 specify，不建立資料夾。
2. **Given** 目標資料夾已存在，**When** 按「② 建立專案」，**Then** 拒絕並說明，不覆寫任何檔案。
3. **Given** 建立成功，**When** 查看交付指令，**Then** 依序為 constitution → specify →（clarify）→ plan → UI 設計 → tasks →（analyze）→ implement，每行可直接貼上，說明在上一行 `#` 註解，指令名稱與新專案實際安裝的 skill 一致。
4. **Given** UI 字型大小設為 16，**When** 建立專案，**Then** UI 設計提示詞與新專案 CLAUDE.md 都寫明 16pt。

---

### Edge Cases

- 專案名稱含空白或中文 → 驗證不過，提示允許字元（英數字與 `. _ -`，首字須英數字）。
- `specify init` 超過 5 分鐘 → 視為失敗並顯示已收集的輸出。
- Claude 回應缺少 `<<<CONSTITUTION>>>` 或 `<<<FEATURE>>>` 標記 → 提示解析失敗，原始回應仍顯示供使用者手動處理。
- 新專案已有 `CLAUDE.md`（例如 specify 版本未來會產生）→ 不覆寫。
- 圖片過大 → 目前不檢查，由 API 拒絕並顯示錯誤（已知限制）。
- 未知圖片副檔名 → 一律以 `image/png` 送出（已知限制）。

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 系統 MUST 啟動時以環境變數 `ANTHROPIC_API_KEY` 預填 API Key，且 Key 只存在記憶體。
- **FR-002**: 系統 MUST 提供模型下拉選單，預設選第一項。
- **FR-003**: 系統 MUST 支援載入多個程式碼檔並合併為輸入。
- **FR-004**: 系統 MUST 支援附加一張圖片（png/jpg/jpeg/gif/webp）以 Base64 送出。
- **FR-005**: 產生期間 MUST 停用產生按鈕並顯示狀態，結束後恢復。
- **FR-006**: 系統 MUST 讓使用者在存檔前編輯輸出內容，並以 UTF-8 無 BOM 存檔。
- **FR-007**: 第 3 頁 MUST 驗證專案名稱、上層資料夾存在、UI 字型大小在 6–72、草稿非空白，且目標資料夾不存在。
- **FR-008**: 第 3 頁 MUST 依 `specify init --help` 決定使用 `--integration claude` 或 `--ai claude`，並帶 `--non-interactive`（若支援）。
- **FR-009**: 第 3 頁 MUST 由新專案實際安裝的 skill／command 偵測交付指令名稱，缺少的步驟以 ⚠ 列出。
- **FR-010**: 第 3 頁 MUST 在新專案寫入 `docs/spec-kit-input/constitution-draft.md`、`feature-description.md`，CLAUDE.md 僅在不存在時寫入，`.git` 不存在時執行 `git init`。
- **FR-011**: 主視窗 MUST 預設最大化，所有控制項字型 14 pt，且可由 VS2019 設計工具開啟編輯。

### Key Entities

- **SKILL.md**：Agent Skill 規格文件；YAML frontmatter（name、description）＋ Markdown 本文。
- **Spec Kit 輸入**：專案原則草稿（constitution）與功能描述（feature），由 Claude 以標記分段輸出。
- **交付指令（Handoff）**：一組依序貼到 Claude Code 的指令行與 `#` 說明行。

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 使用者從開啟程式到存下第一份 SKILL.md，不需閱讀說明文件即可完成。
- **SC-002**: 建立新專案後，交付指令逐行貼上即可在 Claude Code 執行，無需手改指令名稱。
- **SC-003**: 任何失敗情境都有可讀的錯誤訊息，沒有無回應或靜默失敗。

## Assumptions

- 使用者在 Windows 上執行，且可連線 `api.anthropic.com`。
- 第 3 頁使用者已自行安裝 Spec Kit CLI（`specify`）；`git`、`claude` 為選用。
- 本工具為單人桌面工具，不需帳號、權限或多人共用設定。
- 目前沒有自動化測試專案；驗證以手動操作 UI 為主（見 plan.md 技術債）。
