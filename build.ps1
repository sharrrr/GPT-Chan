$ErrorActionPreference = 'Stop'
$runtime = Join-Path $PSScriptRoot 'plugins\gpt-chan\runtime'
dotnet publish (Join-Path $PSScriptRoot 'app\GPTChan.csproj') -c Release -o $runtime --nologo
if ($LASTEXITCODE) { throw 'Build failed.' }
foreach ($case in Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'tests') -Filter '*.cjs') {
  node.exe $case.FullName
  if ($LASTEXITCODE) { throw $case.Name }
}
$exe = Join-Path $runtime 'GPTChan.exe'
& $exe --doctor | Out-String
if ($LASTEXITCODE) { throw 'Doctor failed.' }
