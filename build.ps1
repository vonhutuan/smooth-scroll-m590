$ErrorActionPreference = 'Stop'

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source = Join-Path $scriptDir 'SmoothScrollM590.cs'
$output = Join-Path $scriptDir 'SmoothScrollM590.exe'

if (-not (Test-Path $csc)) {
    Write-Error "C# compiler not found at: $csc"
    exit 1
}

& $csc /nologo /optimize+ /platform:x64 /target:winexe /r:System.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "/out:$output" $source

if ($LASTEXITCODE -ne 0) {
    Write-Error "Compilation failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}

Write-Host "Built: $output"
