<#
.SYNOPSIS
  一鍵上版：檢查 → 建置 → 測試 → 提交 → 推送 → 開 PR 頁面。

.DESCRIPTION
  合併（Squash and merge）刻意不自動做，須在 GitHub 網頁或 gh 由人確認。
  任何檢查失敗即停止，不提交任何東西。

.PARAMETER Message
  commit 訊息，格式「類型: 中文描述」，類型限 feat/fix/chore/docs/test/refactor。

.PARAMETER Branch
  在 main 上執行時要開的新分支名；省略則由訊息推出（例：feat: 新增匯出 → feat/新增匯出）。

.PARAMETER AllowDesigner
  確定這次要改版面時才加；否則 MainForm.Designer.cs 有變動會被擋下（VS2019 設計工具存檔常誤改版面）。

.PARAMETER DryRun
  只做檢查、建置、測試，不提交、不推送。

.PARAMETER Yes
  略過「確定提交？」詢問。

.EXAMPLE
  .\上版.ps1 "feat: 新增匯出功能"
  .\上版.ps1 "fix: 修正圖片大小檢查" -DryRun
#>
param(
    [Parameter(Mandatory = $true, Position = 0)][string]$Message,
    [string]$Branch,
    [switch]$AllowDesigner,
    [switch]$DryRun,
    [switch]$Yes
)

$ErrorActionPreference = 'Stop'
# git 輸出 UTF-8；主控台若是 Big5（cp950），中文分支名與檔名會被解成亂碼
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)
Set-Location -LiteralPath $PSScriptRoot

function Stop-Ship([string]$reason) {
    Write-Host "✗ $reason" -ForegroundColor Red
    exit 1
}
function Step([string]$text) { Write-Host "`n▶ $text" -ForegroundColor Cyan }

# 1. 訊息格式：與全域 Git 規則一致，CI 若加 commit 格式檢查也不會紅
if ($Message -notmatch '^(feat|fix|chore|docs|test|refactor): \S.*$') {
    Stop-Ship "訊息格式須為「類型: 中文描述」，類型限 feat/fix/chore/docs/test/refactor。收到：$Message"
}
$type = $Matches[1]

# 2. 分支：禁止直接提交到 main（一律走 PR + Squash merge）
$current = (git branch --show-current).Trim()
if ($current -eq 'main') {
    if (-not $Branch) {
        $desc = ($Message -replace '^[a-z]+: ', '') -replace '[\s~^:?*\[\\]+', ''
        $Branch = "$type/$desc"
    }
    Step "目前在 main，將開新分支 $Branch"
} elseif ($Branch -and $Branch -ne $current) {
    Stop-Ship "目前在分支 $current，但指定了 -Branch $Branch；請先切到正確分支再執行。"
} else {
    $Branch = $current
    Step "使用目前分支 $Branch"
}

# 3. 變更清單
$changes = git status --porcelain
if (-not $changes) { Stop-Ship "沒有任何變更可提交。" }
Step "變更清單"
$changes | ForEach-Object { Write-Host "   $_" }

# 4. 設計工具誤存檔防護（2026-12-15 曾因此把跑版提交進 main）
if (-not $AllowDesigner -and ($changes -match 'MainForm\.Designer\.cs')) {
    Stop-Ship ("MainForm.Designer.cs 有變動。若不是刻意改版面：git restore MainForm.Designer.cs；" +
               "若是刻意改的，先 F5 確認畫面正常，再加 -AllowDesigner 重跑。")
}

# 5. 機密掃描：API Key 只能存在記憶體（專案憲章原則 II）
#    規則字串拆開寫避免掃到本腳本自己；core.quotepath=false 讓中文檔名可被讀取
# 只看新增的行：移除金鑰的變更不該被擋
$diff = @(git diff HEAD | Where-Object { $_ -match '^\+' -and $_ -notmatch '^\+\+\+' }) + (git -c core.quotepath=false ls-files --others --exclude-standard | ForEach-Object { Get-Content -LiteralPath $_ -Raw -ErrorAction SilentlyContinue })
if (($diff -join "`n") -match ('sk-' + 'ant-')) {
    Stop-Ship "變更內容含有 sk-ant-（疑似 API Key），已停止。請移除後重跑。"
}

# 6. 建置與測試：用 Release，避免 VS 偵錯中被鎖住的 Debug exe 讓建置失敗
Step "建置（Release）"
dotnet build SkillGeneratorApp.sln -c Release --nologo -v q
if ($LASTEXITCODE -ne 0) { Stop-Ship "建置失敗。" }

Step "單元測試"
dotnet test tests/SkillGeneratorApp.Tests/SkillGeneratorApp.Tests.csproj -c Release --nologo --no-build
if ($LASTEXITCODE -ne 0) { Stop-Ship "測試失敗。" }

if ($DryRun) {
    Write-Host "`n✓ DryRun：檢查、建置、測試都通過；未提交、未推送。" -ForegroundColor Green
    exit 0
}

# 7. 確認後提交
if (-not $Yes) {
    $answer = Read-Host "`n確定以「$Message」提交到分支 $Branch 並推送？(y/N)"
    if ($answer -notin @('y', 'Y')) { Stop-Ship "已取消，未做任何變更。" }
}

if ($current -eq 'main') {
    git switch -c $Branch
    if ($LASTEXITCODE -ne 0) { Stop-Ship "開分支失敗（分支 $Branch 可能已存在）。" }
}

git add -A
# 訊息寫入無 BOM 的 UTF-8 檔再交給 git，避免 Windows PowerShell 5.1 傳中文參數時亂碼
$msgFile = Join-Path $env:TEMP "ship-msg-$PID.txt"
[System.IO.File]::WriteAllText($msgFile, $Message, (New-Object System.Text.UTF8Encoding($false)))
git commit -F $msgFile
$commitExit = $LASTEXITCODE
Remove-Item -LiteralPath $msgFile -ErrorAction SilentlyContinue
if ($commitExit -ne 0) { Stop-Ship "提交失敗。" }

Step "推送"
git push -u origin HEAD
if ($LASTEXITCODE -ne 0) { Stop-Ship "推送失敗（網路或權限問題）；提交已在本機，可修正後再執行 git push -u origin HEAD。" }

# 8. 開 PR：有登入 gh 就直接建，否則開瀏覽器比較頁
Step "開 PR"
$ghReady = $false
if (Get-Command gh -ErrorAction SilentlyContinue) {
    # PowerShell 5.1 在 ErrorActionPreference=Stop 下會把原生指令的 stderr 當成終止錯誤，未登入時 gh 會寫 stderr
    $ErrorActionPreference = 'Continue'
    gh auth status *> $null
    $ghReady = ($LASTEXITCODE -eq 0)
    $ErrorActionPreference = 'Stop'
}
if ($ghReady) {
    gh pr create --fill --base main
} else {
    $remote = (git remote get-url origin).Trim() -replace '\.git$', '' -replace '^git@github\.com:', 'https://github.com/'
    $url = "$remote/compare/main...$([uri]::EscapeDataString($Branch).Replace('%2F', '/'))?expand=1"
    Write-Host "   開啟 $url"
    Start-Process $url
}

Write-Host "`n✓ 已推送。接著在 GitHub 選「Squash and merge」合併，再執行：git switch main; git pull" -ForegroundColor Green
