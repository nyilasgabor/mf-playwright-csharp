<#
.SYNOPSIS
  Exercise 28/c – publishing the Cucumber report online (TS/JS: cucumber-js --publish).

.DESCRIPTION
  The Reqnroll "message" formatter creates a report in Cucumber Messages (ndjson) format
  (reqnroll.json → formatters.message). This script follows the publishing protocol of the
  Cucumber Reports service (reports.cucumber.io), the same way as cucumber-js --publish:
    1. GET https://messages.cucumber.io/api/reports → an upload URL in the Location header of the response,
       and the URL for viewing the report in the response body;
    2. PUT the ndjson file to the upload URL.
  Anyone with the printed URL can view the report in a browser.
  WARNING: this makes the report publicly available (anyone who has the link can view it).

.EXAMPLE
  dotnet test PlaywrightCucumber --filter "Category=positive"
  .\PlaywrightCucumber\Publish-CucumberReport.ps1
#>
param(
    [string]$Ndjson = (Join-Path $PSScriptRoot 'bin\Debug\net8.0\reports\cucumber-report.ndjson'),
    [string]$Token = $env:CUCUMBER_PUBLISH_TOKEN   # optional: for a private report
)

$ErrorActionPreference = 'Stop'
if (-not (Test-Path $Ndjson)) { throw "Report not found: $Ndjson – run the tests first (dotnet test)." }

$headers = @{}
if ($Token) { $headers['Authorization'] = "Bearer $Token" }

# 1. requesting an upload location (the redirect is not followed, the Location header is needed)
$request = [System.Net.HttpWebRequest]::Create('https://messages.cucumber.io/api/reports')
$request.Method = 'GET'
$request.AllowAutoRedirect = $false
foreach ($k in $headers.Keys) { $request.Headers.Add($k, $headers[$k]) }
$response = $request.GetResponse()
$uploadUrl = $response.Headers['Location']
$banner = (New-Object System.IO.StreamReader($response.GetResponseStream())).ReadToEnd()
$response.Close()
if (-not $uploadUrl) { throw "The service did not return an upload URL." }

# 2. uploading the report
Invoke-WebRequest -Method Put -Uri $uploadUrl -InFile $Ndjson -ContentType 'application/x-ndjson' -UseBasicParsing | Out-Null

Write-Host $banner
$link = [regex]::Match($banner, 'https://reports\.cucumber\.io/reports/[\w-]+').Value
if ($link) { Write-Host "Online report: $link" -ForegroundColor Green }
