<#
.SYNOPSIS
  一鍵上版：檢查 → 建置 → 測試 → 提交 → 推送 → 開 PR 頁面。（由 SkillGeneratorApp 產生的通用版）

.DESCRIPTION
  建置／測試指令依專案根目錄自動偵測：*.sln → dotnet；package.json → npm；
  pyproject.toml／requirements.txt → pytest。偵測不到時會以黃字明確提示「已跳過」。
  合併（Squash and merge）刻意不自動做，須在 GitHub 網頁或 gh 由人確認。
  任何檢查失敗即停止，不提交任何東西。

.PARAMETER Message
  commit 訊息，格式「類型: 中文描述」，類型限 feat/fix/chore/docs/test/refactor。

.PARAMETER Branch
  在 main／master 上執行時要開的新分支名；省略則由訊息推出（例：feat: 新增匯出 → feat/新增匯出）。

.PARAMETER AllowDesigner
  確定這次要改 WinForms 版面時才加；否則 *.Designer.cs 有變動會被擋下（VS 設計工具存檔常誤改版面）。

.PARAMETER DryRun
  只做檢查、建置、測試，不提交、不推送。

.PARAMETER Yes
  略過「確定提交？」詢問。

.EXAMPLE
  .\上版.ps1 "feat: 新增匯出功能"
  .\上版.ps1 "fix: 修正登入錯誤" -DryRun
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
function Invoke-Checked([string]$label, [scriptblock]$command) {
    Step $label
    & $command
    if ($LASTEXITCODE -ne 0) { Stop-Ship "$label 失敗。" }
}

# 1. 訊息格式：Conventional Commits 的中文版，CI 若檢查 commit 格式也不會紅
if ($Message -notmatch '^(feat|fix|chore|docs|test|refactor): \S.*$') {
    Stop-Ship "訊息格式須為「類型: 中文描述」，類型限 feat/fix/chore/docs/test/refactor。收到：$Message"
}
$type = $Matches[1]

# 2. 分支：主分支一律走 PR；但全新 repo 的第一個 commit 沒有主分支可比較，直接提交到 main
git rev-parse --verify --quiet HEAD *> $null
$isFirstCommit = ($LASTEXITCODE -ne 0)
$current = (git branch --show-current).Trim()
$mainNames = @('main', 'master')
if ($isFirstCommit) {
    $Branch = 'main'
    Step "全新 repo：第一個 commit 直接建立在 main"
} elseif ($mainNames -contains $current) {
    if (-not $Branch) {
        $desc = ($Message -replace '^[a-z]+: ', '') -replace '[\s~^:?*\[\\]+', ''
        $Branch = "$type/$desc"
    }
    Step "目前在 $current，將開新分支 $Branch"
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

# 4. WinForms 設計工具誤存檔防護：設計工具會重算並寫死版面，常把畫面弄壞
if (-not $AllowDesigner -and ($changes -match '\.Designer\.cs')) {
    Stop-Ship ("*.Designer.cs 有變動。若不是刻意改版面：git restore <檔名>；" +
               "若是刻意改的，先執行程式確認畫面正常，再加 -AllowDesigner 重跑。")
}

# 5. 機密防護：.env 與金鑰一旦推上遠端就只能撤銷，無法收回
#    規則字串刻意拆開寫，否則本腳本自己被修改時會被自己的規則擋下；
#    core.quotepath=false 讓中文檔名不被跳脫成 \344… 而讀不到內容
$envFiles = $changes | Where-Object { $_ -match '(^|[\\/ ])\.env(\.[^\\/]*)?$' -and $_ -notmatch '\.env\.example$' }
if ($envFiles) { Stop-Ship ".env 類檔案不可提交（請加入 .gitignore）：$($envFiles -join ', ')" }
$untracked = git -c core.quotepath=false ls-files --others --exclude-standard
# 只看新增的行：移除金鑰的變更不該被擋
$tracked = if ($isFirstCommit) { @() } else { git diff HEAD | Where-Object { $_ -match '^\+' -and $_ -notmatch '^\+\+\+' } }
$content = @($tracked) + @($untracked | ForEach-Object { Get-Content -LiteralPath $_ -Raw -ErrorAction SilentlyContinue })
if (($content -join "`n") -match ('sk-' + 'ant-|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|ghp_[A-Za-z0-9]{30,}')) {
    Stop-Ship "變更內容疑似含有 API Key／私鑰，已停止。請移除後重跑。"
}

# 6. 建置與測試：依專案類型偵測；用 Release，避免偵錯中被鎖住的 Debug 輸出讓建置失敗
$sln = Get-ChildItem -Path . -Filter *.sln -File | Select-Object -First 1
if ($sln) {
    Invoke-Checked "建置（dotnet，$($sln.Name)）" { dotnet build $sln.FullName -c Release --nologo -v q }
    Invoke-Checked "測試（dotnet）" { dotnet test $sln.FullName -c Release --nologo --no-build }
} elseif (Test-Path package.json) {
    $scripts = (Get-Content package.json -Raw | ConvertFrom-Json).scripts
    if ($scripts -and $scripts.build) { Invoke-Checked "建置（npm run build）" { npm run build } }
    if ($scripts -and $scripts.test) { Invoke-Checked "測試（npm test）" { npm test } }
    if (-not ($scripts -and ($scripts.build -or $scripts.test))) {
        Write-Host "⚠ package.json 沒有 build／test 指令，已跳過建置與測試。" -ForegroundColor Yellow
    }
} elseif ((Test-Path pyproject.toml) -or (Test-Path requirements.txt)) {
    if ((Test-Path tests) -or (Test-Path test)) {
        Invoke-Checked "測試（pytest）" { python -m pytest -q }
    } else {
        Write-Host "⚠ 找不到 tests 資料夾，已跳過測試。" -ForegroundColor Yellow
    }
} else {
    Write-Host "⚠ 未偵測到 .sln／package.json／pyproject.toml，已跳過建置與測試。" -ForegroundColor Yellow
}

if ($DryRun) {
    Write-Host "`n✓ DryRun：檢查通過；未提交、未推送。" -ForegroundColor Green
    exit 0
}

# 7. 確認後提交
if (-not $Yes) {
    $answer = Read-Host "`n確定以「$Message」提交到分支 $Branch 並推送？(y/N)"
    if ($answer -notin @('y', 'Y')) { Stop-Ship "已取消，未做任何變更。" }
}

if ($isFirstCommit) {
    git branch -M main
} elseif ($mainNames -contains $current) {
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

# 8. 推送：新專案常尚未設定遠端，提交已在本機，給出下一步而非默默結束
# 不用 git remote get-url：無 origin 時它寫 stderr，PowerShell 5.1 在 Stop 模式下會直接中斷
$remote = if ((git remote) -contains 'origin') { git remote get-url origin } else { $null }
if (-not $remote) {
    Write-Host "`n⚠ 已提交到本機，但尚未設定遠端 origin，未推送。" -ForegroundColor Yellow
    Write-Host "   先在 GitHub 建立空的 repo，再執行：git remote add origin <網址>; git push -u origin $Branch"
    exit 0
}
Step "推送"
git push -u origin HEAD
if ($LASTEXITCODE -ne 0) { Stop-Ship "推送失敗（網路或權限問題）；提交已在本機，可修正後再執行 git push -u origin HEAD。" }

if ($isFirstCommit) {
    Write-Host "`n✓ 第一個 commit 已推送到 main。之後的變更會自動開分支、走 PR。" -ForegroundColor Green
    exit 0
}

# 9. 開 PR：有登入 gh 就直接建，否則開瀏覽器比較頁
Step "開 PR"
$base = if ($mainNames -contains $current) { $current } else { 'main' }
$ghReady = $false
if (Get-Command gh -ErrorAction SilentlyContinue) {
    # PowerShell 5.1 在 ErrorActionPreference=Stop 下會把原生指令的 stderr 當成終止錯誤，未登入時 gh 會寫 stderr
    $ErrorActionPreference = 'Continue'
    gh auth status *> $null
    $ghReady = ($LASTEXITCODE -eq 0)
    $ErrorActionPreference = 'Stop'
}
if ($ghReady) {
    gh pr create --fill --base $base
} else {
    $web = $remote.Trim() -replace '\.git$', '' -replace '^git@github\.com:', 'https://github.com/'
    $url = "$web/compare/$base...$([uri]::EscapeDataString($Branch).Replace('%2F', '/'))?expand=1"
    Write-Host "   開啟 $url"
    Write-Host "   （頁面上要按兩次 Create pull request：第一次只是展開表單）"
    Start-Process $url
}

Write-Host "`n✓ 已推送。接著在 GitHub 選「Squash and merge」合併，再執行：git switch $base; git pull" -ForegroundColor Green
