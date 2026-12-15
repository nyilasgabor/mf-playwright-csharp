<#
.SYNOPSIS
  Exercise 17 – Sharding: runs all tests in one go, then split into N shards, in parallel.

.DESCRIPTION
  Playwright for .NET (dotnet test) has no --shard=x/y option, so this script does the splitting:
    1. builds the project and lists the full names of the tests (--list-tests, FullName format),
    2. distributes the test classes round-robin among ShardCount shards,
    3. runs every shard in a separate dotnet test process, in parallel, using --filter,
    4. every shard gets its own TRX report (TestResults\shard-<i>.trx) – the counterpart of the blob report.
  Every shard runs with the number of workers set in .runsettings.
  In CI one machine can run a single shard: -ShardIndex 2 -ShardCount 3  (TS: --shard=2/3)

.EXAMPLE
  .\Exercise17\Run-Shards.ps1                  # full run + 3 shards, with timing
  .\Exercise17\Run-Shards.ps1 -ShardCount 3 -ShardIndex 1 -SkipFullRun
  .\Exercise17\Run-Shards.ps1 -Filter "Category!=IntentionallyFailing"
#>
param(
    [int]$ShardCount = 3,
    [int]$ShardIndex = 0,          # 0 = all shards in parallel on this machine
    [switch]$SkipFullRun,
    [string]$Filter = ""           # optional base filter (e.g. Category!=IntentionallyFailing)
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\PlaywrightAdvanced.csproj' | Resolve-Path
$results = Join-Path $PSScriptRoot '..\TestResults'
New-Item -ItemType Directory -Force $results | Out-Null

Write-Host "== Build ==" -ForegroundColor Cyan
dotnet build $project -v q | Out-Null

# --- 1. full run in one go, with timing ---
if (-not $SkipFullRun) {
    Write-Host "== All tests in a single run ==" -ForegroundColor Cyan
    $fullArgs = @('test', $project, '--no-build', '--logger', 'trx;LogFileName=full.trx')
    if ($Filter) { $fullArgs += @('--filter', $Filter) }
    $full = Measure-Command { & dotnet @fullArgs | Out-Host }
    Write-Host ("Full run time: {0:N1} s" -f $full.TotalSeconds) -ForegroundColor Yellow
}

# --- 2. collecting the test classes ---
$listArgs = @('test', $project, '--no-build', '--list-tests')
$list = & dotnet @listArgs -- NUnit.DisplayName=FullName
$classes = $list |
    Where-Object { $_ -match '^\s{4}\S' } |
    ForEach-Object {
        $name = $_.Trim()
        $name = $name -replace '\(.*\)$', ''          # strip test arguments
        $class = $name.Substring(0, $name.LastIndexOf('.'))
        $class -replace '\(.*\)$', ''                 # strip TestFixture arguments
    } |
    Sort-Object -Unique

Write-Host ("{0} test classes, {1} shards" -f $classes.Count, $ShardCount) -ForegroundColor Cyan

# --- 3. round-robin distribution ---
$shards = @{}
for ($i = 0; $i -lt $classes.Count; $i++) {
    $s = ($i % $ShardCount) + 1
    if (-not $shards.ContainsKey($s)) { $shards[$s] = @() }
    $shards[$s] += $classes[$i]
}

$toRun = if ($ShardIndex -gt 0) { @($ShardIndex) } else { 1..$ShardCount }

# --- 4. running the shards in parallel, in separate processes ---
Write-Host "== Running on $ShardCount shards ==" -ForegroundColor Cyan
$shardTime = Measure-Command {
    $jobs = foreach ($s in $toRun) {
        $shardFilter = ($shards[$s] | ForEach-Object { "FullyQualifiedName~$_" }) -join '|'
        if ($Filter) { $shardFilter = "($shardFilter)&($Filter)" }
        Start-Job -Name "shard-$s" -ArgumentList $project, $shardFilter, $s -ScriptBlock {
            param($p, $f, $i)
            dotnet test $p --no-build --filter $f --logger "trx;LogFileName=shard-$i.trx" 2>&1
        }
    }
    $jobs | Wait-Job | Out-Null
    foreach ($j in $jobs) {
        Write-Host "---- $($j.Name) ----" -ForegroundColor Green
        Receive-Job $j | Select-String -Pattern 'Passed!|Failed!|Total tests|Passed:|Failed:|Skipped:' | Out-Host
        Remove-Job $j
    }
}
Write-Host ("Sharded run time: {0:N1} s" -f $shardTime.TotalSeconds) -ForegroundColor Yellow
Write-Host "Reports: $((Resolve-Path $results).Path)"
