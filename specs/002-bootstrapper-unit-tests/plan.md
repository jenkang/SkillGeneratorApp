# Implementation Plan: SpecKitBootstrapper 單元測試

**Branch**: `test/補SpecKitBootstrapper單元測試` | **Date**: 2026-12-14 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/002-bootstrapper-unit-tests/spec.md`

## Summary

新增一個 xUnit 測試專案（net48），以 ProjectReference 直接測試 `SpecKitBootstrapper` 六個 public static 純函式，不修改受測程式碼。主程式 csproj 排除 `tests\**` 以免 SDK 預設 glob 把測試編進主程式。以 `dotnet test` 一鍵執行，並以刻意破壞驗證測試確實能抓到行為改變。技術決策見 [research.md](research.md)。

## Technical Context

**Language/Version**: C#（LangVersion latest），.NET Framework 4.8

**Primary Dependencies**: xunit 2.9.3、xunit.runner.visualstudio 4.0.2、Microsoft.NET.Test.Sdk 18.13.0、coverlet.collector 10.1.1（皆 exact version，2026-12-14 查證之 latest stable；VS2019 不相容時的降版路徑見 research R2）

**Storage**: N/A（DetectCommands 測試使用 `%TEMP%` 暫存資料夾，測後刪除）

**Testing**: xUnit v2，`dotnet test`；覆蓋率 coverlet（Cobertura）

**Target Platform**: Windows，.NET Framework 4.8

**Project Type**: desktop-app ＋ 測試專案

**Performance Goals**: 全部測試 < 30 秒

**Constraints**: 不呼叫 API／外部程式；不改受測行為；主程式建置與 VS2019 設計工具不受影響

**Scale/Scope**: 6 個受測函式、約 40 個測試案例、1 個測試檔

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 原則 | 評估 | 結果 |
|---|---|---|
| I 判斷交給模型，確定性交給程式碼 | 受測的正是確定性邏輯；測試本身不涉及模型 | ✅ |
| II API Key 只存在記憶體 | 測試不需要也不讀取 Key | ✅ |
| III 設計工具可編輯 | 不動 `MainForm.Designer.cs`；以 quickstart V4 確認 | ✅ |
| IV 產出物可直接被下游使用 | 測試鎖定「交付指令每行可整行貼上、說明在 `#` 行」 | ✅（強化） |
| V 外部工具相容性靠偵測 | 測試鎖定新舊版 specify 參數與新舊指令結構 | ✅（強化） |
| VI 範疇最小、失敗要大聲 | 只測六個函式；不搬動主程式目錄；測試失敗以結束碼回報 | ✅ |
| 技術限制：新增相依需 exact version 並說明理由 | 四個測試套件皆鎖 exact version，僅用於測試專案，不進主程式；理由見 research R1–R2 | ✅ |
| 開發流程：完成前實際執行 | quickstart V1–V7 | ✅ |

**Post-design re-check**: 設計完成後重新檢視，無違反項。唯一修改的正式檔案為 `SkillGeneratorApp.csproj`（加入排除 `tests\**`），不改變主程式輸出內容。

## Project Structure

### Documentation (this feature)

```text
specs/002-bootstrapper-unit-tests/
├── spec.md
├── plan.md              # 本檔
├── research.md          # 框架、版本、隔離、覆蓋率、破壞驗證的決策
├── data-model.md        # 受測輸入輸出與測試夾具
├── quickstart.md        # 執行與驗證情境 V1–V7
├── contracts/
│   └── bootstrapper-pure-functions.md   # 受測函式的現有契約
├── checklists/
│   └── requirements.md
└── tasks.md             # /speckit-tasks 產生
```

### Source Code (repository root)

```text
SkillGeneratorApp/
├── SkillGeneratorApp.csproj          # 修改：加入 Compile/EmbeddedResource/None Remove="tests\**"
├── SpecKitBootstrapper.cs            # 受測，不修改
└── tests/
    └── SkillGeneratorApp.Tests/
        ├── SkillGeneratorApp.Tests.csproj   # net48，xunit，ProjectReference ..\..\SkillGeneratorApp.csproj
        └── SpecKitBootstrapper.test.cs      # 依受測函式以 #region 分組
```

**Structure Decision**: 維持主程式在根目錄不動，測試放 `tests/`。已驗證 VS2019 MSBuild（SDK 5.0.416）與 VS2019 vstest 皆相容最新版測試套件，測試專案已加入 `SkillGeneratorApp.sln`（research R2 不需降版）。

## Complexity Tracking

無違反原則而需特別說明的複雜度。
