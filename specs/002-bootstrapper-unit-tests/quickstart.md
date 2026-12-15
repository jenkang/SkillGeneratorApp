# Quickstart: 執行與驗證 SpecKitBootstrapper 單元測試

## 前置條件

- .NET SDK（本機已有 10.0.404）與 .NET Framework 4.8 Developer Pack。
- 不需要 API Key、不需要 specify／git／claude。

## 執行測試

在 repo 根目錄：

```powershell
dotnet test tests\SkillGeneratorApp.Tests\SkillGeneratorApp.Tests.csproj
```

**預期**：全部通過，結束碼 0，耗時 < 30 秒（spec SC-002）。

## 驗證情境

| # | 驗證什麼 | 怎麼做 | 預期 |
|---|---|---|---|
| V1 | 測試全過 | 上方指令 | `已通過`，失敗 0、略過 0 |
| V2 | 穩定性 | 連續執行 3 次 | 3 次結果相同 |
| V3 | 主程式不受影響 | `dotnet build SkillGeneratorApp.csproj -c Debug` | 0 錯誤；`bin\Debug\net48\` 不含 xunit 組件 |
| V4 | VS2019 相容 | VS2019 開 `SkillGeneratorApp.sln` → 重建方案 → 開主視窗設計工具 | 建置成功、設計工具正常（spec SC-005） |
| V5 | 覆蓋率 | `dotnet test … --collect "XPlat Code Coverage" --results-directory reports\coverage` | 受測六函式行覆蓋率 ≥ 70%（spec SC-004） |
| V6 | 能抓到行為改變 | 依 [research.md R8](research.md) 在複本上刻意破壞 ≥ 3 處 | 每一處都至少 1 個測試失敗（spec SC-003） |
| V7 | 不留垃圾 | 測試後查看 `%TEMP%\sga-tests-*` | 無殘留資料夾 |

受測契約見 [contracts/bootstrapper-pure-functions.md](contracts/bootstrapper-pure-functions.md)。
