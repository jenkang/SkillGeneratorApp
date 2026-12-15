# Data Model: SpecKitBootstrapper 單元測試

本功能不新增執行期資料；以下為測試所操作的輸入／輸出結構與測試夾具。

## 受測輸入／輸出

| 名稱 | 型別 | 來源／意義 | 驗證規則（測試斷言依據） |
|---|---|---|---|
| 專案名稱 | `string` | 使用者輸入，成為資料夾名與命令列參數 | 符合 `^[A-Za-z0-9][A-Za-z0-9._-]*$` 才合法；空白回錯誤 |
| 模型回應 | `string` | Claude 回傳文字 | 需依序含 `<<<CONSTITUTION>>>`、`<<<FEATURE>>>`，兩段 Trim 後皆非空 |
| specify 說明文字 | `string`（可為 null） | `specify init --help` 輸出 | 依是否含 `--integration`／`--script`／`--non-interactive`／`--ignore-agent-tools` 決定參數 |
| 指令對照表 | `Dictionary<string,string>` | 步驟名 → `/指令名` | 鍵僅限 `WorkflowSteps` 七個步驟；找不到的步驟不出現 |
| 交付指令 | `string`（多行） | 給使用者逐行貼上 | 步驟順序固定；說明行以 `#` 開頭；缺步驟時末行 ⚠ |
| UI 設計提示詞 | `string`（單行） | 交付指令中的 UI 步驟 | 不含 `\r`／`\n`；字型大小出現在 CSS 與 UI 基準兩處 |

## 測試夾具

### 暫存專案資料夾（TempProjectDir）

- **生命週期**：測試類別建構子建立 → 測試結束 `Dispose()` 遞迴刪除。
- **路徑**：`%TEMP%\sga-tests-<Guid>`，每個測試實例唯一。
- **可建立的結構**：
  - 新版：`.claude/skills/<名稱>/`（資料夾）
  - 舊版：`.claude/commands/<名稱>.md`（檔案）
- **不變量**：不得指向 repo 目錄；測試失敗也必須清除（`Dispose` 不拋例外）。

## 步驟順序（不變量）

`WorkflowSteps` = constitution → specify → clarify → plan → tasks → analyze → implement；交付指令中 UI 設計提示詞固定位於 plan 與 tasks 之間。
