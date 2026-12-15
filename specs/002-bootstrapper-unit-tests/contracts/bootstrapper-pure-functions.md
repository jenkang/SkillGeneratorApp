# Contract: SpecKitBootstrapper 純函式（受測介面）

本文件記錄測試所鎖定的**現有**契約。修改以下任一行為須同步更新測試與本文件。

## ValidateProjectName(string name) → string

| 輸入 | 回傳 |
|---|---|
| null／空字串／全空白 | `"專案名稱不可空白。"` |
| 不符 `^[A-Za-z0-9][A-Za-z0-9._-]*$` | `"專案名稱只能使用英數字與 . _ -，且須以英數字開頭。"` |
| 其餘 | `null`（合法） |

## TryParseGeneratedInputs(string text, out string constitution, out string feature) → bool

- `text` 為 null／空 → `false`，兩個 out 皆 `null`。
- 缺任一標記，或 `<<<FEATURE>>>` 出現在 `<<<CONSTITUTION>>>` 之前 → `false`，兩個 out 皆 `null`。
- 否則 `constitution` = 兩標記之間文字 Trim；`feature` = FEATURE 標記之後全部文字 Trim；兩者皆非空才回 `true`。
- 第一個標記之前的文字一律捨棄。

## BuildInitArguments(string projectName, string initHelpText) → string

- 開頭固定 `init "<projectName>"`。
- help 含 `--integration` → ` --integration claude`，否則 ` --ai claude`。
- help 含 `--script` → ` --script ps`；含 `--non-interactive` → ` --non-interactive`；含 `--ignore-agent-tools` → ` --ignore-agent-tools`（依此順序附加）。
- `initHelpText` 為 null 視同空字串，不拋例外。

## DetectCommands(string projectDir) → Dictionary<string,string>

- 收集 `.claude/skills/` 下子資料夾名（先）與 `.claude/commands/*.md` 檔名（後，去副檔名）。
- 對每個 `WorkflowSteps` 步驟，取第一個「最後一段（以最後的 `-` 或 `.` 切分）不分大小寫等於步驟名」的名稱，值為 `"/" + 名稱`。
- 資料夾不存在 → 略過，不拋例外；無符合 → 該步驟不在結果中。

## BuildHandoff(string projectDir, Dictionary<string,string> commands, string techStack, int uiFontSizePt) → string

- 行序：`# 於終端機執行：` → `cd "<projectDir>"` → `claude` → 空行 → `# 進入 Claude Code…` → constitution 行 → specify 行 → `#（選用）…clarify` 說明 → clarify 指令 → plan 行 → `#（有使用者介面的專案）…` 說明 → UI 設計提示詞 → tasks 行 → `#（選用）…analyze` 說明 → analyze 行 → implement 行。
- 步驟指令取 `commands[step]`，缺少時用 `/speckit-<step>`。
- plan 行為 `<plan指令> 技術棧：<techStack.Trim()>`；techStack 空白時為「依 constitution 與規格選擇合適技術棧」。
- 有缺少步驟時，最後追加空行與 `# ⚠ 未在 .claude 中偵測到以下步驟的指令…：<以 ", " 連接的步驟名>`。

## BuildUiDesignPrompt(int uiFontSizePt) → string

- 單行（不含換行）。
- 含 `docs/ui/`、`body { font-size: <N>pt }`、`基本字型 <N>pt`、`plan.md`、`並請我確認`。
- 不驗證範圍（範圍由 UI 與 CreateProjectAsync 把關）。
