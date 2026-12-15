# Tasks: SpecKitBootstrapper 單元測試

**Input**: Design documents from `/specs/002-bootstrapper-unit-tests/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/bootstrapper-pure-functions.md, quickstart.md

**Tests**: 本功能本身即為測試；每個 User Story 的「實作」就是撰寫該故事的測試案例，受測程式碼 `SpecKitBootstrapper.cs` 不修改（spec FR-005）。

**Organization**: 依 User Story 分 Phase；所有測試寫在同一檔 `SpecKitBootstrapper.test.cs`（research R5），以 `#region` 分隔，因此同檔任務不標 [P]。

## Format: `[ID] [P?] [Story] Description`

## Path Conventions

- 主程式：repo 根目錄（`SkillGeneratorApp.csproj`、`SpecKitBootstrapper.cs`）
- 測試：`tests/SkillGeneratorApp.Tests/`

---

## Phase 1: Setup (Shared Infrastructure)

- [X] T001 在 `SkillGeneratorApp.csproj` 新增 ItemGroup：`<Compile Remove="tests\**" />`、`<EmbeddedResource Remove="tests\**" />`、`<None Remove="tests\**" />`（research R3），並以 `dotnet build SkillGeneratorApp.csproj -c Debug` 確認 0 錯誤
- [X] T002 建立 `tests/SkillGeneratorApp.Tests/SkillGeneratorApp.Tests.csproj`：net48、`ImplicitUsings=disable`、`Nullable=disable`、`LangVersion=latest`、`IsPackable=false`；PackageReference exact version `xunit 2.9.3`、`xunit.runner.visualstudio 4.0.2`、`Microsoft.NET.Test.Sdk 18.13.0`、`coverlet.collector 10.1.1`（research R1–R2）；`ProjectReference ..\..\SkillGeneratorApp.csproj`（research R4）
- [X] T003 `dotnet restore` 與 `dotnet build tests/SkillGeneratorApp.Tests/SkillGeneratorApp.Tests.csproj` 確認可建置；確認主程式 `bin\Debug\net48\` 不含 xunit 組件（quickstart V3）

---

## Phase 2: Foundational (Blocking Prerequisites)

- [X] T004 建立 `tests/SkillGeneratorApp.Tests/SpecKitBootstrapper.test.cs` 骨架：類別 `SpecKitBootstrapperTests : IDisposable`，建構子於 `%TEMP%` 建立 `sga-tests-<Guid>`、`Dispose()` 遞迴刪除且不拋例外；輔助方法 `MakeSkillDir(name)`、`MakeCommandFile(name)`、`AllSteps()`（見 data-model.md「暫存專案資料夾」）；檔頭註解說明本檔目的與「為何重要」寫法慣例
- [X] T005 以一個 smoke 測試執行 `dotnet test`，確認測試探索與執行管線可用

**Checkpoint**: 測試專案可建置、可執行、主程式不受影響

---

## Phase 3: User Story 1 - 交付指令與提示詞的回歸保護 (Priority: P1) 🎯 MVP

**Goal**: 鎖定 BuildHandoff 與 BuildUiDesignPrompt 的契約（contracts/bootstrapper-pure-functions.md 對應兩節）

**Independent Test**: 只執行本 region 的測試即可；把任一說明移到指令同一行時至少一個測試失敗

- [X] T006 [US1] 在 `SpecKitBootstrapper.test.cs` 的 `#region BuildUiDesignPrompt` 撰寫：單行（不含 `\r`／`\n`）；字型 16 時含 `font-size: 16pt` 與 `基本字型 16pt` 且不含 `14pt`；含 `docs/ui/`、`plan.md`、`並請我確認`；邊界值 6、72 照常帶入（spec US1 情境 4、5；Edge Cases）
- [X] T007 [US1] 在 `#region BuildHandoff` 撰寫：七步驟齊全時各指令依 constitution → specify → clarify → plan → UI 提示詞 → tasks → analyze → implement 順序出現（以行索引比對），且無 ⚠ 行（US1 情境 1）
- [X] T008 [US1] 同 region：缺少步驟時以 `/speckit-<step>` 推測名稱出現，最後一行為 ⚠ 並列出所有缺少步驟（含空字典時列出全部七個）（US1 情境 2）
- [X] T009 [US1] 同 region：techStack 空白／null 時 plan 行帶預設文字；前後空白被 Trim；字型 16 帶入 UI 提示詞行（US1 情境 3、4）
- [X] T010 [US1] 同 region：clarify、analyze、UI 提示詞的上一行以 `#` 開頭；clarify 指令行等於指令本身（無附加說明）；每一行皆不含 `\r` 殘留、指令行不以空白開頭；`cd` 行以雙引號包住 projectDir（US1 情境 6）

**Checkpoint**: US1 測試全過

---

## Phase 4: User Story 2 - 模型回應解析與專案名稱驗證 (Priority: P2)

**Goal**: 鎖定 TryParseGeneratedInputs 與 ValidateProjectName 契約

**Independent Test**: 只執行本兩個 region；移除 `f < c` 順序檢查時至少一個測試失敗

- [X] T011 [US2] 在 `#region TryParseGeneratedInputs` 撰寫：正常回應切出兩段並 Trim；前言不納入；FEATURE 之後文字全部歸入 feature（US2 情境 1；Edge Cases）
- [X] T012 [US2] 同 region：以 `[Theory]` 涵蓋 null、空字串、缺 CONSTITUTION、缺 FEATURE、順序顛倒、constitution 段空白、feature 段空白 → 回傳 false；缺標記／順序顛倒時兩個 out 為 null（US2 情境 2；contracts 對應節）
- [X] T013 [US2] 在 `#region ValidateProjectName` 以 `[Theory]` 撰寫：合法名稱（`MyApp`、`a`、`App.Core`、`my_app-2`、`9lives`）回 null；空白類回「不可空白」訊息；`.app`、`_app`、`-app`、`my app`、`專案`、`a/b`、`a;b`、`a"b` 回字元規則訊息（US2 情境 3、4）

**Checkpoint**: US1、US2 測試全過

---

## Phase 5: User Story 3 - specify 參數組合與指令偵測的相容性 (Priority: P3)

**Goal**: 鎖定 BuildInitArguments 與 DetectCommands 契約

**Independent Test**: 只執行本兩個 region；移除 `--non-interactive` 判斷或改用 `Contains` 比對時至少一個測試失敗

- [X] T014 [US3] 在 `#region BuildInitArguments` 撰寫：新版 help（含四個選項）→ 完整字串等於 `init "X" --integration claude --script ps --non-interactive --ignore-agent-tools`；舊版 help → `--ai claude` 且不含 `--non-interactive`；null／空 help 不拋例外且用 `--ai`；名稱以雙引號包住（US3 情境 1–3）
- [X] T015 [US3] 在 `#region DetectCommands` 撰寫：新版 skills 資料夾結構 → `/speckit-plan` 形式且七步齊全；舊版 commands `.md` 結構 → `/speckit.plan` 形式；無 `.claude` → 空字典（US3 情境 4、5、7；data-model.md 暫存專案資料夾）
- [X] T016 [US3] 同 region：`speckit-planning`、`speckit-converge`、`speckit-checklist` 不誤配任何步驟；`SpecKit-Plan` 不分大小寫仍配到 plan；新舊結構並存時選新版；`.claude/commands` 下非 `.md` 檔被忽略（US3 情境 6；Edge Cases）

**Checkpoint**: 全部 User Story 測試通過

---

## Phase 6: Polish & Cross-Cutting Concerns

- [X] T017 執行 quickstart V1、V2：`dotnet test` 全過，連續 3 次結果一致，記錄耗時（spec SC-002）
- [X] T018 執行 quickstart V5：覆蓋率輸出到 `reports/coverage/`，計算六個受測方法（含 `LastSegment`）行覆蓋率 ≥ 70%（spec SC-004）
- [X] T019 執行 quickstart V6：在 scratch 複本上依 research R8 套用 4 種刻意破壞，各自確認至少 1 個測試失敗後丟棄複本（spec SC-003、FR-008）
- [X] T020 執行 quickstart V7：確認 `%TEMP%\sga-tests-*` 無殘留
- [X] T021 VS2019 相容性（research R2）：以 VS2019 MSBuild 建置 `SkillGeneratorApp.sln`（未含測試專案）確認主程式不受影響；嘗試將測試專案加入 sln 並以 VS2019 MSBuild 建置——成功則保留，失敗則移出 sln 並於 plan.md 記錄原因
- [X] T022 更新文件：`CLAUDE.md`「啟動 & 測試」改為測試指令與位置、移除「目前無測試專案」；`specs/001-baseline-skill-generator/plan.md` TD-2 標為已處理；`.gitignore` 確認 `reports/` 已排除

---

## Dependencies & Execution Order

### Phase Dependencies

- Phase 1 → Phase 2 → Phase 3/4/5（三個 User Story 彼此獨立）→ Phase 6
- T001 必須先於 T002（否則測試專案建立後主程式會把測試檔編入而建置失敗）

### User Story Dependencies

- US1、US2、US3 互不依賴，皆只依賴 Phase 2 的測試骨架

### Within Each User Story

- 同一檔案，依任務編號順序撰寫；每個 Phase 結束跑一次 `dotnet test`

### Parallel Opportunities

- 測試集中於單一檔案，撰寫不平行；Phase 6 的 T017／T018／T020 可在同一次執行後一起檢查
- T019（scratch 複本）與 T021（VS2019 建置）互不影響，可並行

## Parallel Example: Phase 6

```text
T019 在 scratch 複本做破壞驗證
T021 在原 repo 用 VS2019 MSBuild 建置方案
```

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Phase 1–2 → 2. Phase 3（US1）→ 3. `dotnet test` 驗證 → 交付指令格式已受保護

### Incremental Delivery

Setup → US1（交付指令）→ US2（解析／驗證）→ US3（相容性）→ Polish（覆蓋率、破壞驗證、VS2019、文件）

## Notes

- 每個測試方法上方必須有 `// 為何重要：…` 註解（spec FR-002）
- 撰寫中若發現疑似缺陷：記錄於本檔末「待討論」，不修改受測程式碼（spec FR-005）
- 不得呼叫 API、執行外部程式或讀寫 repo 內 `.claude/`（spec FR-003、FR-004）

---

## 執行結果（2026-12-14）

| 驗證 | 結果 |
|---|---|
| T017 V1／V2 | 55 個測試全過；連續 3 次結果一致，每次約 4–5 秒（測試本身 0.4–0.6 秒） |
| T018 V5 覆蓋率 | 受測 7 個方法（含 `LastSegment`）83/83 行 = **100%**；範圍外 `FindOnPath`、`BuildClaudeMd`、`RunProcess` 為 0%（預期） |
| T019 V6 破壞驗證 | M1 移除 `--non-interactive` → 1 失敗；M2 clarify 說明移同行 → 3 失敗；M3 移除 `f < c` → 1 失敗；M4 改用 Contains 比對 → 1 失敗。4/4 皆被抓到，失敗測試皆為對應行為的測試 |
| T020 V7 | `%TEMP%\sga-tests-*` 殘留 0 |
| T021 VS2019 | VS2019 MSBuild（SDK 5.0.416）建置含測試專案的方案成功；VS2019 `vstest.console` 執行 55/55 通過 → 測試專案已加入 `SkillGeneratorApp.sln`，不需降版 |
| T022 文件 | CLAUDE.md 測試指令與約束、baseline plan TD-2、`reports/` 已在 .gitignore |

## 待討論

無。撰寫過程未發現受測函式的缺陷；兩項「記錄現有行為」的測試（FEATURE 後文字全歸功能描述、新舊結構並存時新版優先）若日後要改行為，需同步更新測試。
