# Research: SpecKitBootstrapper 單元測試

**Date**: 2026-12-14 | **Spec**: [spec.md](spec.md)

套件版本皆於 2026-12-14 查詢 nuget.org `v3-flatcontainer`（最新 stable，不含預覽版）。

## R1. 測試框架

- **Decision**: xUnit v2 `xunit 2.9.3`（`xunit` 套件的最新 stable）。
- **Rationale**: 支援 .NET Framework 4.8；`[Fact]`／`[Theory]＋[InlineData]` 適合本次大量「輸入 → 預期」的表格式案例（專案名稱、參數組合）；每個測試類別實例獨立，配合 `IDisposable` 管理暫存資料夾最直觀。
- **Alternatives considered**:
  - `xunit.v3 4.0.4`：支援 net472+，但測試專案須為 Exe、依賴較新工具鏈，與 VS2019／SDK 5.0.416 相容性風險較高；本次不需要 v3 新功能。
  - `MSTest 4.5.3`：可行，但資料驅動語法較冗長，且 4.x 對 VS2019 支援不明確。

## R2. 測試執行器與 SDK 套件

- **Decision**: `Microsoft.NET.Test.Sdk 18.13.0`、`xunit.runner.visualstudio 4.0.2`、`coverlet.collector 10.1.1`（皆最新 stable）。
- **Rationale**: Test.Sdk 18.13.0 支援 .NETFramework 4.6.2；runner 4.0.2 支援 .NETFramework 4.7.2，兩者皆涵蓋 net48。主要執行路徑為命令列 `dotnet test`（spec FR-006），本機 SDK 10.0.404 可直接使用。
- **Risk**: VS2019 16.11 建置方案時會選用 SDK 5.0.416，最新版 Test.Sdk／runner 可能需要較新的 MSBuild。
- **Fallback**（依序嘗試，結果記錄於 tasks.md）：
  1. 測試專案不加入 `SkillGeneratorApp.sln`，只以 `dotnet test` 執行 → 保證 VS2019 開方案、建置主程式不受影響（spec SC-005）。
  2. 若要在 VS2019 Test Explorer 執行，降為 `xunit.runner.visualstudio 3.1.5`、`Microsoft.NET.Test.Sdk 17.14.1` 後重驗。
- **Alternatives considered**: 直接採用舊版套件 → 違反全域規則《相依鎖 exact version》「起點鎖查證後的 latest stable」，僅在驗證失敗時降版並記錄原因。

## R3. 主程式不得編入測試程式碼

- **Decision**: 測試專案放 `tests/SkillGeneratorApp.Tests/`，主程式 `SkillGeneratorApp.csproj` 加入 `<Compile Remove="tests\**" />`、`<EmbeddedResource Remove="tests\**" />`、`<None Remove="tests\**" />`。
- **Rationale**: 主程式 csproj 位於 repo 根目錄，SDK 預設 glob `**/*.cs` 會把子資料夾所有 `.cs`（含測試與其 `obj/`）編進主程式，造成缺少 xunit 參考的編譯錯誤或把測試編入產品（spec FR-007）。
- **Alternatives considered**: 把主程式搬到 `src/` → 改動既有結構、影響 VS2019 方案與使用者習慣，超出本功能範圍（constitution VI 範疇最小）。

## R4. 測試專案如何引用受測程式碼

- **Decision**: 測試專案 `net48`，`<ProjectReference Include="..\..\SkillGeneratorApp.csproj" />`。
- **Rationale**: `SpecKitBootstrapper` 為 `public static class`，受測六個方法皆為 `public static`，不需 `InternalsVisibleTo` 或調整可見性，符合 FR-005（不改既有行為）。SDK 風格專案可引用 WinExe 專案。
- **Alternatives considered**: 連結原始碼檔（`<Compile Include="..\..\SpecKitBootstrapper.cs" Link=...>`）→ 測的是複本編譯結果而非實際組件，且需手動同步相依。

## R5. 檔案命名與「為何重要」的呈現

- **Decision**: 依全域規則《測試分層與覆蓋率》命名 `<模組>.test.<副檔名>` → `SpecKitBootstrapper.test.cs`；類別內以 `#region` 依受測函式分組。每個測試方法上方以 `// 為何重要：…` 註解說明使用者影響；方法名稱描述行為（`方法_情境_預期`）。
- **Rationale**: 規則與 C# 慣例（`*Tests.cs`）衝突時，依全域規則（使用者明確訂定，較新）；《測試驗證意圖》要求說明 why，註解比 `DisplayName` 更不受工具顯示限制。
- **Alternatives considered**: 每函式一檔 → 本次規模（約 40 個案例）單檔可讀，拆檔增加導覽成本。

## R6. DetectCommands 的檔案系統隔離

- **Decision**: 測試類別建構子在 `Path.GetTempPath()` 下建立 `sga-tests-<Guid>` 資料夾，`Dispose()` 遞迴刪除；每個測試自行建立所需的 `.claude/skills/*`、`.claude/commands/*.md`。
- **Rationale**: xUnit 每個測試建立新類別實例 → 天然隔離、可平行；不觸碰 repo 本身的 `.claude/`（spec FR-004）。

## R7. 覆蓋率量測範圍

- **Decision**: `dotnet test --collect "XPlat Code Coverage"` 產生 Cobertura XML，只計算六個受測方法（含其使用的 `LastSegment`）的行覆蓋率，門檻 70%（spec SC-004）；報告輸出到 `reports/`（已 gitignore）。
- **Rationale**: `CreateProjectAsync`、`FindOnPath`、`RunProcess`、`BuildClaudeMd` 需外部程式或屬建立流程，不在本次範圍，納入計算會稀釋數字而無意義。

## R8. 「測試能抓到行為改變」的驗證（spec FR-008／SC-003）

- **Decision**: 實作完成後，在 scratch 複本上逐一套用至少 3 種刻意破壞並執行測試，確認失敗後還原：
  1. `BuildInitArguments` 移除 `--non-interactive` 判斷。
  2. `BuildHandoff` 把 clarify 的說明移到指令同一行。
  3. `TryParseGeneratedInputs` 移除 `f < c` 順序檢查。
  4. （加碼）`DetectCommands` 改用 `Contains` 取代最後一段比對。
- **Rationale**: 直接證明測試驗證的是意圖而非巧合；在複本上操作，不污染工作區。
