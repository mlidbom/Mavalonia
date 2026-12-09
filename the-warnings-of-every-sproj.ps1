#Requires -Version 7
<#
.SYNOPSIS
Builds Mavalonia's solution anew and tells its warnings: how many of each rule, most first, how many in each sproj, then
each warning; or with -Rule only those of the rules it names.

.DESCRIPTION
For working down the rules that .editorconfig turns off only until they are fixed, under OFF ONLY UNTIL FIXED: delete a
rule's line, run this with -Rule and that rule, and fix what it tells.

It compiles every sproj anew, as MSBuild reports a sproj's warnings only in a build that compiles it: after a build that
finds a sproj up to date, its "0 Warning(s)" says nothing of the code. It builds in Debug, as CI does. It ends with the
count, and exits 1 while there is any warning, as CI's build, with -warnaserror, refuses them.

Runs from the repository's folder whatever folder it is started in.

.EXAMPLE
pwsh C:/Dev/Mavalonia/the-warnings-of-every-sproj.ps1 -Counts

.EXAMPLE
pwsh C:/Dev/Mavalonia/the-warnings-of-every-sproj.ps1 -Rule CA2000, CA2213
#>
param(
   # The rules to tell the warnings of, such as CA2000. All of them when left out.
   [string[]]$Rule,
   # Only how many there are of each rule and in each sproj, not each warning.
   [switch]$Counts
)

$ErrorActionPreference = 'Stop'
$Rule = @($Rule | ForEach-Object { $_ -split ',' } | ForEach-Object Trim | Where-Object { $_ }) # pwsh -File passes "CA2000,CA2213" as one string.

$warningsTheBuildReported = Join-Path ([IO.Path]::GetTempPath()) "mavalonia-warnings-of-a-build-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').log"

Push-Location $PSScriptRoot
try
{
   # -maxCpuCount:8: machine-manager, which decides what runs on this machine, asks every build to keep to 8 nodes.
   $said = @(dotnet build Mavalonia.slnx --no-incremental -maxCpuCount:8 -fileLogger "-fileLoggerParameters:LogFile=$warningsTheBuildReported;WarningsOnly;Verbosity=quiet")
   if($LASTEXITCODE -ne 0) { throw "The build failed:`n$(($said | Where-Object { $_ -match ': error ' } | ForEach-Object Trim | Select-Object -Unique) -join "`n")" }
}
finally
{
   Pop-Location
}

$warnings = @(Get-Content -LiteralPath $warningsTheBuildReported |
              Where-Object { $_ -match ': warning ' } |
              ForEach-Object Trim |
              Select-Object -Unique |
              ForEach-Object {
                 $ruleOfTheWarning = if($_ -match ': warning (?<rule>[^:\s]*)\s*:') { $Matches.rule } else { '(no rule)' }
                 $sproj = if($_ -match '\[(?<project>[^\]]+?\.\w+proj)(::[^\]]*)?\]\s*$') { [IO.Path]::GetFileNameWithoutExtension($Matches.project) } else { '(no sproj)' }
                 [pscustomobject]@{ Rule = $ruleOfTheWarning; Sproj = $sproj; Line = $_ }
              })
Remove-Item -LiteralPath $warningsTheBuildReported -ErrorAction Ignore

$told = if($Rule) { @($warnings | Where-Object Rule -in $Rule) } else { $warnings }

foreach($ofARule in $told | Group-Object Rule | Sort-Object Count, Name -Descending)
{
   $inSprojs = @($ofARule.Group.Sproj | Select-Object -Unique).Count
   "{0,6} {1} in {2} sproj{3}" -f $ofARule.Count, $ofARule.Name, $inSprojs, $(if($inSprojs -eq 1) { '' } else { 's' })
}
''
foreach($ofASproj in $told | Group-Object Sproj | Sort-Object Count, Name -Descending)
{
   "{0,6} in {1}" -f $ofASproj.Count, $ofASproj.Name
}
if(-not $Counts)
{
   ''
   $told | ForEach-Object Line
}
''
"Warnings in the solution: $($warnings.Count)$(if($Rule) { ", of which $($told.Count) of $($Rule -join ', ')" })."
if($warnings.Count -gt 0) { exit 1 }
