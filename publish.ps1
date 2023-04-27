param ($apiKey = $(Read-Host "NuGet API Key"))

$thisDir = Split-Path $MyInvocation.MyCommand.Definition -Parent

$ErrorActionPreference = "Stop"

$srcDir = "$thisDir\src"
$project = "ClientLib\NBoomackClient.csproj"
$packageDir = "$thisDir\bin\Release"
$packageName = "NBoomackClient"

$srcDir = Resolve-Path $srcDir
Push-Location $srcDir
dotnet build -c Release $project
dotnet pack -c Release --no-restore --no-build -o $packageDir $project
Pop-Location

$packageDir = Resolve-Path $packageDir
Push-Location $packageDir
foreach ($package in (Get-ChildItem "${packageName}.*.nupkg")) {
    dotnet nuget push $package -s https://api.nuget.org/v3/index.json -k $apiKey --skip-duplicate
}
Pop-Location
