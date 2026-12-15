# Implementation Plan: SkillGeneratorApp 現況基準（Baseline）

**Branch**: `001-baseline-skill-generator` | **Date**: 2026-12-14 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-baseline-skill-generator/spec.md`

**Note**: 本計畫記錄的是**已完成的實作**（由程式碼反推），供後續功能比對與延伸。

## Summary

單一 WinForms 桌面程式，三個分頁共用上方 API 設定。分頁 1、2 把輸入組成 user message，搭配 `SkillPrompts` 的 system prompt 呼叫 Anthropic Messages API，結果顯示在可編輯文字框後存成 SKILL.md。分頁 3 先由 Claude 產生 Spec Kit 輸入草稿，再由 `SpecKitBootstrapper` 以子行程執行 `specify init`、寫檔、`git init`，最後組出交付指令。

## Technical Context

**Language/Version**: C#（LangVersion latest），.NET Framework 4.8

**Primary Dependencies**: Windows Forms、Newtonsoft.Json 13.0.3、System.Net.Http 4.3.4

**Storage**: 無資料庫；只寫使用者選擇的 SKILL.md 與新專案資料夾內的檔案

**Testing**: 無測試專案（技術債）；目前以手動 UI 操作與 scratch 驗證程式驗證

**Target Platform**: Windows 10/11 桌面

**Project Type**: desktop-app（單一專案）

**Performance Goals**: API 呼叫 timeout 5 分鐘；`specify init` timeout 5 分鐘

**Constraints**: Designer 可解析（見 constitution III）；API Key 不落地（constitution II）

**Scale/Scope**: 單人工具，1 個視窗、3 個分頁、約 70 個控制項

## Constitution Check

| 原則 | 現況 | 結果 |
|---|---|---|
| I 判斷交給模型 | 參數組合、指令偵測、標記解析皆為程式碼 | ✅ |
| II API Key 只存記憶體 | 程式邏輯符合；原含 Key 的註解已於 2026-12-14 刪除 | ✅（該 Key 仍須撤銷，見 TD-1） |
| III 設計工具可編輯 | InitializeComponent 已改為設計工具格式，VS2019 確認可開啟 | ✅ |
| IV 產出物可直接使用 | 無 BOM 存檔、交付指令單行可貼 | ✅ |
| V 偵測而非寫死 | `--help` 偵測參數、掃描 skills/commands | ✅ |
| VI 失敗要大聲 | MessageBox／執行紀錄；⚠ 列出缺少步驟 | ✅ |

## Project Structure

### Documentation (this feature)

```text
specs/001-baseline-skill-generator/
├── spec.md   # 現況規格（反推）
└── plan.md   # 本檔
```

### Source Code (repository root)

```text
SkillGeneratorApp/
├── Program.cs                進入點
├── MainForm.Designer.cs      版面（InitializeComponent，VS2019 設計工具可編輯）
├── MainForm.cs               事件處理、執行期狀態、RunGenerationAsync、SaveMarkdown
├── AnthropicApiClient.cs     /v1/messages 呼叫（文字＋圖片）
├── SkillPrompts.cs           三個 system prompt 常數
├── SpecKitBootstrapper.cs    分頁 3：驗證、specify init、寫檔、git init、交付指令
├── app.manifest              DPI 宣告
├── .specify/                 Spec Kit 設定、範本、腳本、專案原則
├── .claude/skills/speckit-*  Claude Code 用的 Spec Kit 指令
├── specs/                    各功能規格（本資料夾）
└── docs/                     使用手冊、導入說明
```

**Structure Decision**: 維持單一專案。各檔案的職責與資料流詳見根目錄 `CLAUDE.md`「技術架構」。

## 技術債（後續功能可排入）

| 編號 | 項目 | 影響 |
|---|---|---|
| TD-1 | `MainForm.cs` 開頭註解曾含 API Key（2026-12-14 已刪除註解） | 該 Key 曾存在原始碼，須至 Anthropic Console 撤銷 |
| TD-2 | ~~無測試專案~~（2026-12-14 已補：`specs/002-bootstrapper-unit-tests`，55 個測試，受測函式行覆蓋率 100%） | UI 與 API 呼叫仍無自動測試 |
| TD-3 | ~~非 git repo、無 `.gitignore`~~（2026-12-14 已建立，尚未首次 commit） | — |
| TD-4 | 圖片無大小檢查、未知副檔名當 PNG | 過大圖片只能等 API 拒絕 |
| TD-5 | README 未提 `ANTHROPIC_API_KEY` 預填、仍寫 VS2022 | 文件與實際不符 |
| TD-6 | 分頁 3「技術棧」列下方有空白 | 版面美觀 |

## Complexity Tracking

無違反原則而需特別說明的複雜度。
