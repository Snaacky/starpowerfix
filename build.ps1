param([string]$RuntimeDirectory)

$ErrorActionPreference = 'Stop'
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source

$sdkVersion = & $dotnet --version
if ($LASTEXITCODE -ne 0) { throw 'A .NET SDK is required.' }
$sdkList = & $dotnet --list-sdks
if ($LASTEXITCODE -ne 0) { throw 'Could not locate the .NET SDK.' }
$sdkPattern = '^' + [regex]::Escape($sdkVersion) + ' \[(.+)\]$'
$compiler = $null
foreach ($sdk in $sdkList) {
    if ($sdk -match $sdkPattern) {
        $compiler = Join-Path $Matches[1] "$sdkVersion/Roslyn/bincore/csc.dll"
        break
    }
}
if (!$compiler -or !(Test-Path -LiteralPath $compiler)) {
    throw "Could not locate the C# compiler for SDK $sdkVersion."
}

if (!$RuntimeDirectory) {
    $runtimes = & $dotnet --list-runtimes
    if ($LASTEXITCODE -ne 0) { throw 'Could not locate the .NET 6 runtime.' }
    foreach ($runtime in $runtimes) {
        if ($runtime -match '^Microsoft\.NETCore\.App (6\.0\.\d+) \[(.+)\]$') {
            $RuntimeDirectory = Join-Path $Matches[2] $Matches[1]
        }
    }
}
if (!$RuntimeDirectory) { throw 'Install the .NET 6 SDK, then run this script again.' }

$references = @(Get-ChildItem -LiteralPath "$PSScriptRoot/lib" -Filter '*.dll' -File)
if (!$references.Count) { throw 'Missing build references: include lib/ in the checkout.' }
$referencePaths = @($references.FullName)
foreach ($name in @(
    'System.Private.CoreLib.dll', 'System.Runtime.dll', 'System.Collections.dll',
    'System.Diagnostics.TraceSource.dll', 'System.Console.dll', 'netstandard.dll'
)) {
    $path = Join-Path $RuntimeDirectory $name
    if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing .NET 6 reference: $path" }
    $referencePaths += (Resolve-Path -LiteralPath $path).Path
}

$output = Join-Path $PSScriptRoot 'bin/StarPowerFix.dll'
New-Item -ItemType Directory -Path (Split-Path $output) -Force | Out-Null
$compilerArgs = @(
    '/nologo', '/noconfig', '/nostdlib+', '/target:library', '/optimize+', '/deterministic+',
    "/out:$output", "$PSScriptRoot/StarPowerFix/Plugin.cs"
)
$compilerArgs += $referencePaths | ForEach-Object { "/reference:$_" }

& $dotnet exec $compiler @compilerArgs
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
Write-Output "Built $output"
