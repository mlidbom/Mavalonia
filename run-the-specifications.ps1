#Requires -Version 7
<#
.SYNOPSIS
Builds and runs Mavalonia's specifications, all of them or the classes whose names match -Filter.

.DESCRIPTION
The facts of Mavalonia.Markdown.Controls.Specifications run one at a time in a process, as Avalonia has one UI thread in each. So its
classes are divided among several processes, side by side. The other specifications run beside them, in a process for each sproj.

It exits with 1 when a fact fails, and when one of those that were to run has no result.

.EXAMPLE
pwsh C:/Dev/Mavalonia/run-the-specifications.ps1 -Filter Text_shown_as_a_link

.EXAMPLE
pwsh run-the-specifications.ps1 -Solution ci/Mavalonia.CI.Package.slnx
Those of the package alone, without building the plugins for IDEs.
#>
param(
   # A part of the names of the specification classes to run, such as Text_shown_as_a_link. All of them when left out.
   [string]$Filter,

   # The solution that is built, and whose specifications are run, from the repository's folder.
   [string]$Solution = 'Mavalonia.slnx',

   # How many processes the specifications of the controls are divided among. More than one for every two processors gains nothing.
   # One can't run them all: the names of all classes are longer than the arguments that Windows takes.
   [ValidateRange(2, 64)][int]$Processes = [Math]::Clamp([Environment]::ProcessorCount / 4, 4, 8),

   # Runs only one shard of the classes, such as when several machines each run one: from 0 to -ShardCount less one.
   [int]$Shard = 0,
   [ValidateRange(1, 64)][int]$ShardCount = 1,

   # Runs what is built already.
   [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$dividedSproj = 'Mavalonia.Markdown.Controls.Specifications'
$results = Join-Path $PSScriptRoot artifacts/specification-results
$startedProcesses = [Collections.Generic.List[Diagnostics.Process]]::new()

if($Shard -notin 0..($ShardCount - 1)) { throw "There is no shard $Shard of $ShardCount`: they are 0 to $($ShardCount - 1)." }

# The path of the program of each sproj of the solution that has specifications.
function Get-SpecificationPrograms
{
   $solutionFile = Get-Item (Join-Path $PSScriptRoot $Solution)
   $sprojs = ([xml](Get-Content $solutionFile -Raw)).SelectNodes('//Project/@Path').Value | Where-Object { $_ -like '*.Specifications*' }
   $found = $sprojs | ForEach-Object -Parallel { @{ Sproj = $_; Program = dotnet msbuild (Join-Path $using:solutionFile.DirectoryName $_) -getProperty:RunCommand } }
   foreach($sproj in $sprojs)
   {
      $program = [string]($found | Where-Object { $_.Sproj -eq $sproj }).Program
      if(!$program -or !(Test-Path $program -PathType Leaf)) { throw "$sproj has no program to run: '$program'. Is it built?" } # Otherwise it would be left out, and all look as if it had passed.
      $program
   }
}

# What the program lists, such as its classes. Sorted, so that every machine divides the same list.
function Get-Listed([string]$program, [string]$what)
{
   $listed = [string[]]@(& $program -list $what | Where-Object { $_ })
   if(!$listed) { throw "$program lists no $what." }

   [Array]::Sort($listed, [StringComparer]::Ordinal)
   $listed
}

# One of the $count shards of $items. Neighbours are in different ones, as slow specifications are often beside each other.
function Select-Shard([string[]]$items, [int]$shard, [int]$count)
{
   for($item = $shard; $item -lt $items.Count; $item += $count) { $items[$item] }
}

# The classes of the program whose names match -Filter, and of those the ones of this shard.
function Get-ClassesToRun([string]$program)
{
   Select-Shard @(Get-Listed $program classes | Where-Object { $_ -like "*$Filter*" }) $Shard $ShardCount
}

function Get-MethodsOf([string]$program, [string[]]$classes)
{
   $ofTheseClasses = [Collections.Generic.HashSet[string]]::new($classes)
   Get-Listed $program methods | Where-Object { $ofTheseClasses.Contains($_.Substring(0, $_.LastIndexOf('.'))) }
}

# Starts the program for the classes: in several processes if they are divided, and otherwise in one.
function Start-Specifications([string]$program, [string[]]$classes)
{
   $sproj = [IO.Path]::GetFileNameWithoutExtension($program)
   $count = if($sproj -eq $dividedSproj) { [Math]::Min($Processes, $classes.Count) } else { 1 }
   for($process = 0; $process -lt $count; $process++)
   {
      Start-SpecificationProcess $program @(Select-Shard $classes $process $count) ($count -eq 1 ? $sproj : "$sproj.$($process + 1)")
   }
}

function Start-SpecificationProcess([string]$program, [string[]]$classes, [string]$name)
{
   if(!$classes) { throw "$name has no classes, and without any the program would run all of them." }

   $start = [Diagnostics.ProcessStartInfo]::new($program)
   $start.UseShellExecute = $false
   $start.CreateNoWindow = $true
   $start.RedirectStandardOutput = $true
   $start.RedirectStandardError = $true
   $start.WorkingDirectory = $PSScriptRoot
   $resultFile = Join-Path $results "$name.xml"
   foreach($argument in @('-noColor', '-noLogo', '-xml', $resultFile) + @($classes | ForEach-Object { '-class', $_ })) { $start.ArgumentList.Add($argument) }

   $process = [Diagnostics.Process]::Start($start)
   $startedProcesses.Add($process)
   [pscustomobject]@{
      Name = $name
      Process = $process
      Ended = $process.WaitForExitAsync()
      Output = $process.StandardOutput.ReadToEndAsync()
      Errors = $process.StandardError.ReadToEndAsync()
      ResultFile = $resultFile
   }
}

# The results of all of them, each shown as soon as it has ended.
function Complete-Specifications([Collections.Generic.List[object]]$running)
{
   while($running.Count -gt 0)
   {
      do { $ended = [Threading.Tasks.Task]::WaitAny([Threading.Tasks.Task[]]$running.Ended, 500) } while($ended -lt 0) # Ctrl+C has no effect during a wait.
      Complete-SpecificationProcess $running[$ended]
      $running.RemoveAt($ended)
   }
}

# The results of the process. All that it wrote is shown when it failed.
function Complete-SpecificationProcess($run)
{
   $tests = if(Test-Path $run.ResultFile) { @(([xml](Get-Content $run.ResultFile -Raw)).SelectNodes('//test')) } else { @() }
   $failed = @($tests | Where-Object result -eq 'Fail').Count
   if($run.Process.ExitCode -ne 0) { Write-Host $run.Output.Result $run.Errors.Result }
   Write-Host ('{0}: {1} facts, {2} failed, {3:0} s, exit code {4}' -f $run.Name, $tests.Count, $failed, ($run.Process.ExitTime - $run.Process.StartTime).TotalSeconds, $run.Process.ExitCode)
   [pscustomobject]@{ Methods = @($tests | ForEach-Object { "$($_.type).$($_.method)" }); Facts = $tests.Count; HasFailed = $run.Process.ExitCode -ne 0 }
}

Push-Location $PSScriptRoot
try
{
   if(!$NoBuild) { dotnet build $Solution --verbosity quiet }
   $watch = [Diagnostics.Stopwatch]::StartNew()
   if(Test-Path $results) { Remove-Item $results -Recurse -Force }
   $null = New-Item $results -ItemType Directory

   $expected = [Collections.Generic.List[string]]::new()
   $running = [Collections.Generic.List[object]]::new()
   foreach($program in Get-SpecificationPrograms)
   {
      $classes = @(Get-ClassesToRun $program)
      if(!$classes) { continue }

      $expected.AddRange([string[]]@(Get-MethodsOf $program $classes))
      $running.AddRange([object[]]@(Start-Specifications $program $classes))
   }

   if($running.Count -eq 0) { throw "No class of the specifications in $Solution has $Filter in its name." }

   $completed = Complete-Specifications $running

   # A mistake in how they are divided would otherwise look as if all had passed.
   $withoutResult = @([Linq.Enumerable]::Except([string[]]$expected, [string[]]@($completed.Methods)))
   if($withoutResult) { Write-Host "$($withoutResult.Count) have no result:`n$($withoutResult -join "`n")" }

   $failed = @($completed | Where-Object HasFailed).Count -gt 0 -or $withoutResult.Count -gt 0
   Write-Host ('{0}: {1} facts in {2:0} s' -f ($failed ? 'FAILED' : 'Passed'), ($completed | Measure-Object Facts -Sum).Sum, $watch.Elapsed.TotalSeconds)
   exit ($failed ? 1 : 0)
}
finally
{
   $startedProcesses | Where-Object { !$_.HasExited } | ForEach-Object { $_.Kill($true) } # After an error, or Ctrl+C.
   Pop-Location
}
