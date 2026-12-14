# 將既有專案導入 Spec Kit：以 SkillGeneratorApp 為例

> 情境：專案已經有程式碼，但沒有規格文件。目標是讓之後的新功能都走 Spec Kit 流程，並讓 Claude Code 了解現況。
> 本專案已於 2026-12-14 完成以下步驟 1–5；步驟 6 之後是日常使用方式。
> 與「新專案」的差異：新專案用 SkillGeneratorApp 分頁 3 一鍵建立；既有專案要手動 `specify init --here`，並**反推**現況文件。

---

## 總覽

| 步驟 | 動作 | 產出 | 本專案狀態 |
|---|---|---|---|
| 0 | 準備：備份、確認工具 | 備份副本 | ✅ |
| 1 | 在專案根目錄執行 `specify init --here` | `.specify/`、`.claude/skills/speckit-*` | ✅ |
| 2 | 確認既有檔案未被覆寫 | 雜湊比對結果 | ✅ 13 個檔案皆未變 |
| 3 | 撰寫專案原則（constitution） | `.specify/memory/constitution.md` | ✅ |
| 4 | 反推現況規格與計畫（baseline） | `specs/001-baseline-skill-generator/spec.md`、`plan.md` | ✅ |
| 5 | 設定目前功能指標、更新 CLAUDE.md | `.specify/feature.json`、`CLAUDE.md` | ✅ |
| 6 | 新功能走 Spec Kit 流程 | `specs/002-…/` | 待使用 |

---

## 步驟 0：準備

1. **備份**：本專案不是 git repo，先完整複製一份（排除 `bin/`、`obj/`、`.vs/`）。若是 git repo，確認工作區乾淨並開新分支即可。
2. **確認工具**：
   ```powershell
   specify --help
   claude --version
   ```
3. **記錄現有檔案雜湊**，以便事後確認沒有被覆寫：
   ```powershell
   Get-ChildItem -File | Get-FileHash | Export-Csv hash-before.csv
   ```

## 步驟 1：初始化 Spec Kit

在專案根目錄執行：

```powershell
$env:PYTHONIOENCODING='utf-8'; $env:PYTHONUTF8='1'; $env:NO_COLOR='1'
'' | specify init --here --force --non-interactive --integration claude --script ps --ignore-agent-tools
```

| 參數 | 用途 |
|---|---|
| `--here` | 在目前資料夾初始化（不建立子資料夾） |
| `--force` | 資料夾非空時不詢問，直接合併 |
| `--non-interactive` | 不跳出選單；**沒有這個參數又沒指定 integration 時會預設選 Copilot** |
| `--integration claude` | 安裝 Claude Code 用的 `/speckit-*` 指令 |
| `--script ps` | 使用 PowerShell 腳本（Windows） |
| `--ignore-agent-tools` | 不檢查 `claude` 是否已安裝 |
| 前面的 `'' \|` 與環境變數 | 關閉標準輸入、避免中文與色碼輸出亂碼 |

新增的內容：

```text
.specify/
├── memory/constitution.md          專案原則（初始為範本，步驟 3 填寫）
├── templates/                      spec／plan／tasks／checklist 範本
├── scripts/powershell/             建立功能、檢查前置條件的腳本
├── workflows/                      內建 SDD 工作流程定義
└── integration.json 等             安裝設定
.claude/skills/
├── speckit-constitution/  speckit-specify/  speckit-clarify/
├── speckit-plan/  speckit-tasks/  speckit-analyze/
├── speckit-implement/  speckit-checklist/  speckit-converge/
```

> `specify init` **不會**建立 `CLAUDE.md`，也**不會**執行 `git init`。

## 步驟 2：確認既有檔案未被覆寫

```powershell
$b = Import-Csv hash-before.csv
foreach ($r in $b) { if ((Get-FileHash $r.Path).Hash -ne $r.Hash) { "CHANGED $($r.Path)" } }
```

沒有輸出代表全部未變。本專案 13 個原有檔案皆未變。

## 步驟 3：撰寫專案原則

兩種做法擇一：

- **讓 Claude 起草**：在 Claude Code 執行
  ```text
  /speckit-constitution 依現有程式碼與 CLAUDE.md 歸納專案原則，涵蓋 API Key 不落地、Designer 可編輯、net48 限制、外部工具偵測
  ```
- **手寫**：直接編輯 `.specify/memory/constitution.md`，依範本填寫。

撰寫重點：

1. **從既有約束反推**：`CLAUDE.md`「核心設計約束」「禁止操作」「脆弱區域」裡的每一條，都是原則候選。
2. **每條原則要能檢查**：寫「禁止 X」或「必須 Y」，不寫「盡量」「妥善」。
3. **標出不可妥協項**：本專案為「API Key 只存在記憶體（NON-NEGOTIABLE）」。
4. **加上版本與日期**：之後修訂才有依據。

本專案結果：[constitution.md](../.specify/memory/constitution.md)（6 條原則、技術限制、開發流程、治理規則）。

## 步驟 4：反推現況規格（Baseline）

目的：讓 Claude Code 之後開發新功能時，知道「現在已經有什麼、哪些行為不能被破壞」。

1. 建立資料夾 `specs/001-baseline-<名稱>/`。
2. **spec.md**（依 `.specify/templates/spec-template.md`）：
   - 每個主要功能寫成一個使用者故事，依重要性標 P1、P2、P3。
   - 驗收情境用 Given／When／Then，**寫程式目前實際的行為**，包括錯誤處理。
   - 已知限制寫進 Edge Cases，並註明「已知限制」，不要假裝已處理。
   - Status 寫 `Implemented`。
3. **plan.md**（依 `.specify/templates/plan-template.md`）：
   - Technical Context 填實際技術棧。
   - Constitution Check 逐條對照，**違反的地方誠實標 ❌**，並列入技術債。
   - 列出實際的原始碼結構。
4. 不建 `tasks.md`：baseline 已完成，沒有待執行的任務。

也可讓 Claude 起草：

```text
/speckit-specify 反推現有程式的功能規格作為 baseline，內容須符合現有程式碼實際行為，不新增功能
```

起草後務必**逐條對照程式碼**修正，模型容易寫出程式其實沒有做的事。

本專案結果：
- [spec.md](../specs/001-baseline-skill-generator/spec.md)：3 個使用者故事、11 條功能需求
- [plan.md](../specs/001-baseline-skill-generator/plan.md)：Constitution Check 發現 1 項違反（TD-1），共列 6 項技術債

## 步驟 5：設定功能指標與 CLAUDE.md

1. `.specify/feature.json` 指向目前的功能資料夾，讓 `/speckit-plan`、`/speckit-tasks` 等指令找得到：
   ```json
   { "feature_directory": "specs/001-baseline-skill-generator" }
   ```
   之後執行 `/speckit-specify` 會自動改寫為新功能。
2. 驗證 Spec Kit 腳本讀得到：
   ```powershell
   pwsh -File .specify\scripts\powershell\check-prerequisites.ps1 -Json
   ```
   應輸出 `FEATURE_DIR` 為 `specs\001-baseline-skill-generator`。
3. `CLAUDE.md` 加上「文件目錄規範」，說明 `.specify/`、`specs/`、`docs/` 各放什麼。

## 步驟 6：之後開發新功能

在專案根目錄執行 `claude`，依序：

```text
/speckit-specify <新功能描述>
/speckit-clarify
/speckit-plan
/speckit-tasks
/speckit-analyze
/speckit-implement
```

建議第一批功能從 baseline plan.md 的技術債挑選，例如：

```text
/speckit-specify 為 SpecKitBootstrapper 的純函式（專案名稱驗證、標記解析、specify 參數組合、指令偵測、交付指令產生）建立 xUnit 單元測試專案，不修改既有行為
```

```text
/speckit-specify 載入圖片時檢查檔案大小，超過 5 MB 時提示並拒絕載入；未知副檔名不再當作 PNG，改為提示不支援
```

**有 UI 變更的功能**：在 `/speckit-plan` 之後加 UI 設計步驟（見[使用手冊第 7 節](使用手冊.md#7-交付給-claude-code-之後)），並遵守 constitution III（Designer 可編輯、14 pt）。

## 附錄：新專案 vs. 既有專案

| 項目 | 新專案（分頁 3） | 既有專案（本文件） |
|---|---|---|
| 初始化 | 程式自動執行 `specify init <名稱>` | 手動 `specify init --here --force` |
| 原則來源 | Claude 依需求產生草稿 → 人工修改 | 從現有約束與程式碼反推 |
| 第一份規格 | 要開發的功能 | 現況 baseline（已實作） |
| CLAUDE.md | 程式建立骨架 | 沿用既有，補文件目錄規範 |
| git | 程式自動 `git init` | 自行決定（本專案尚未建立） |
| 第一個開發動作 | `/speckit-implement` 實作 MVP | `/speckit-specify` 開新功能（002） |
