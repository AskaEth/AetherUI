# Aether UI · Unity 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

param(
    [Parameter(Mandatory = $true)][string]$ProjectPath,
    [Parameter(Mandatory = $true)][string]$LogPath,
    [string]$Tuanjie = 'D:/TuanjieEditor/Tuanjie.exe',
    [string]$Method = 'Aether.UI.Tests.AetherAllTestRunner.Run'
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $Tuanjie)) {
    Write-Error "Tuanjie executable not found: $Tuanjie"
    exit 2
}
if (-not (Test-Path -LiteralPath $ProjectPath)) {
    Write-Error "Unity project not found: $ProjectPath"
    exit 2
}
$logDir = Split-Path -Parent $LogPath
if ($logDir -and -not (Test-Path -LiteralPath $logDir)) {
    New-Item -ItemType Directory -Force -Path $logDir | Out-Null
}
if (Test-Path -LiteralPath $LogPath) {
    Remove-Item -LiteralPath $LogPath -Force
}

$unityArgs = @(
    '-batchmode',
    '-nographics',
    '-projectPath', $ProjectPath,
    '-executeMethod', $Method,
    '-quit',
    '-logFile', $LogPath
)

$quotedArgs = @()
foreach ($arg in $unityArgs) {
    if ($arg -match '[\s"]') {
        $quotedArgs += '"' + ($arg -replace '"', '\"') + '"'
    } else {
        $quotedArgs += $arg
    }
}

Write-Output ("Running Tuanjie: " + $Tuanjie + " " + ($unityArgs -join ' '))
# Redirect stdio so helper processes (e.g. the Roslyn compiler server) cannot hold
# the ssh pipe open, and wait only for the main Tuanjie process.
$stdoutPath = $LogPath + '.stdout.txt'
$stderrPath = $LogPath + '.stderr.txt'
$process = Start-Process -FilePath $Tuanjie -ArgumentList $quotedArgs -PassThru `
    -WindowStyle Hidden -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath
# Cache the process handle before waiting so ExitCode stays available after exit.
$null = $process.Handle
$process.WaitForExit()
$exitCode = $process.ExitCode
if ($null -eq $exitCode) {
    $exitCode = 0
}
Write-Output ("Tuanjie exit code: " + $exitCode)

if (-not (Test-Path -LiteralPath $LogPath)) {
    Write-Error "Tuanjie log was not produced: $LogPath"
    exit 3
}

$logText = Get-Content -LiteralPath $LogPath -Raw -Encoding UTF8
$hasPassed = $logText -match 'PASSED \([0-9]+ checks\)'
$hasFailed = $logText -match 'FAILED \('

if ($exitCode -ne 0 -or -not $hasPassed -or $hasFailed) {
    Write-Output '--- Tuanjie log tail ---'
    Get-Content -LiteralPath $LogPath -Tail 160
    exit 1
}

$match = [regex]::Match($logText, 'PASSED \([0-9]+ checks\)')
Write-Output $match.Value
exit 0
