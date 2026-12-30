#Requires -Version 7
<#
.SYNOPSIS
    Validate Bosak.Schema locally. See docs/LOCAL_VALIDATION.md.
.EXAMPLE
    ./tools/validate-local.ps1 Quick -TestProject tests/Bosak.Schema.Tests/Bosak.Schema.Tests.csproj
.EXAMPLE
    ./tools/validate-local.ps1 Release
#>
[CmdletBinding()]
param(
    [Parameter(Position=0)]
    [ValidateSet('Quick','Full','Release')]
    [string]$Level = 'Quick',
    [ValidateNotNullOrEmpty()]
    [string]$TestProject,
    [ValidateNotNullOrEmpty()]
    [string]$Filter
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$root = Split-Path $PSScriptRoot -Parent
$pwsh = Join-Path $PSHOME $(if ($IsWindows) { 'pwsh.exe' } else { 'pwsh' })

function Invoke-ValidationStep([string]$Command, [string[]]$Arguments) {
    Write-Host "Running $Command $Arguments"
    $clock = [Diagnostics.Stopwatch]::StartNew()
    try { & $Command @Arguments }
    finally { Write-Host ('Elapsed {0:N1}s' -f $clock.Elapsed.TotalSeconds) }
    if ($LASTEXITCODE -ne 0) { throw "Validation failed ($LASTEXITCODE) running $Command $Arguments" }
}

function New-ValidationDirectory([string]$Purpose) {
    $name = "fytala-$Purpose-" + [guid]::NewGuid().ToString('N')
    return [IO.Directory]::CreateDirectory((Join-Path ([IO.Path]::GetTempPath()) $name)).FullName
}

function Test-LocalPackage([IO.FileInfo]$Package) {
    $zip = [IO.Compression.ZipFile]::OpenRead($Package.FullName)
    try {
        $spec = @($zip.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        if ($spec.Count -ne 1) { throw "Expected one root nuspec in $Package" }
        $stream = $spec[0].Open()
        try {
            $xml = [xml]::new()
            $xml.XmlResolver = $null
            $xml.Load($stream)
        } finally { $stream.Dispose() }
        $metadata = $xml.package.metadata
        if ([string]::IsNullOrWhiteSpace($metadata.id) -or [string]::IsNullOrWhiteSpace($metadata.version)) {
            throw "Missing package identity in $Package"
        }
        foreach ($entry in $zip.Entries) {
            $stream = $entry.Open()
            try { $stream.CopyTo([IO.Stream]::Null) } finally { $stream.Dispose() }
        }
        Write-Host "Verified $($metadata.id) $($metadata.version)"
    } finally { $zip.Dispose() }
}

Push-Location -LiteralPath $root
try {
    if ($Level -ne 'Quick' -and ($PSBoundParameters.ContainsKey('TestProject') -or $PSBoundParameters.ContainsKey('Filter'))) {
        throw 'TestProject and Filter are available only in Quick mode.'
    }
    $Solution = Join-Path $root 'Bosak.Schema.slnx'
    if ($Level -eq 'Quick' -and !$TestProject -and !$Filter) { $TestProject = 'tests/Bosak.Schema.Tests/Bosak.Schema.Tests.csproj' }
    if ($TestProject) {
        if ($TestProject -notmatch '\.(cs|fs|vb)proj$' -or !(Test-Path -LiteralPath $TestProject -PathType Leaf)) {
            throw "Expected a test project at $TestProject"
        }
        $TestProject = (Get-Item -LiteralPath $TestProject).FullName
    }
    $docs = @('-NoProfile','-File','./tools/check-docs.ps1','-ProjectPath',$root)
    if ($Level -ne 'Quick') { $docs += '-Strict' }
    Invoke-ValidationStep $pwsh $docs
    if ($Level -eq 'Quick') {
        $target = if ($TestProject) { $TestProject } else { $Solution }
        $testArgs = @('test',$target)
        if ($Filter) { $testArgs += @('--filter',$Filter) }
        if ($Filter -or $TestProject) {
            $results = New-ValidationDirectory 'tests'
            Write-Host "Focused test results in $results"
            $testArgs += @('--logger','trx','--results-directory',$results)
        }
        Invoke-ValidationStep dotnet $testArgs
        if ($Filter -or $TestProject) {
            $executed = 0
            foreach ($file in Get-ChildItem -LiteralPath $results -Filter '*.trx' -File -Recurse) {
                $trx = [xml](Get-Content -LiteralPath $file.FullName -Raw)
                $executed += [int]$trx.TestRun.ResultSummary.Counters.executed
            }
            if (!$executed) { throw "No focused tests ran. Check the selection and TRX results in $results" }
        }
    } else {
        Invoke-ValidationStep dotnet @('restore',$Solution)
        Invoke-ValidationStep dotnet @('build',$Solution,'-c','Release','--no-restore')
        Invoke-ValidationStep dotnet @('test',$Solution,'-c','Release','--no-build')
        if ($Level -eq 'Release') {
            $packages = New-ValidationDirectory 'pack'
            Write-Host "Local packages in $packages"
            Invoke-ValidationStep dotnet @('pack',$Solution,'-c','Release','--no-build','--output',$packages)
            $archives = @(Get-ChildItem -LiteralPath $packages -Filter '*.nupkg' -File |
                Where-Object { $_.Name -notlike '*.symbols.nupkg' })
            if (!$archives.Count) { throw 'Release requires at least one packable project.' }
            foreach ($archive in $archives) { Test-LocalPackage $archive }
        }
    }
    Write-Host "$Level validation passed."
} finally { Pop-Location }
