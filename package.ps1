# Builds the download for players: one zip with the program, the README, example pictures and the licences.
# The program includes .NET, so players don't have to install anything.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$project = 'src\IER-Overlay.csproj'
$version = ([xml](Get-Content $project -Raw)).SelectSingleNode('//Version').InnerText
$target = "release\$version"
$folder = "$target\IER Overlay"
$zip = "$target\IER-Overlay-$version.zip"
if (Test-Path $target) { throw "$target already exists. Raise the version first, or delete that folder." }
if (-not (Select-String -Path 'package\README.txt' -SimpleMatch "IER OVERLAY $version" -Quiet)) { throw "README.txt is for another version." }

dotnet publish $project -c Release -r win-x64 --self-contained true -o $folder `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
if ($LASTEXITCODE -ne 0) { throw 'The build failed.' }

# Draws the panel without showing it, to prove that the program has everything it needs.
$check = Start-Process "$folder\IER-Overlay.exe" '--check' -Wait -PassThru
if ($check.ExitCode -ne 0) { throw "The program's own check failed with code $($check.ExitCode)." }

Copy-Item 'package\README.txt' $folder
Copy-Item 'package\licences' $folder -Recurse
Copy-Item 'package\examples' $folder -Recurse

# .NET is part of the program, so its licence and notices come along, from the same packages that were built in.
$assets = Get-Content 'src\obj\project.assets.json' -Raw | ConvertFrom-Json
$packages = $assets.project.restore.packagesPath
$downloads = $assets.project.frameworks.PSObject.Properties.Value.downloadDependencies
foreach ($name in 'Microsoft.NETCore.App.Runtime.win-x64', 'Microsoft.WindowsDesktop.App.Runtime.win-x64') {
    $range = ($downloads | Where-Object name -eq $name).version
    $pack = Join-Path $packages "$($name.ToLower())\$($range.Trim('[', ']').Split(',')[0])"
    $short = $name.Split('.')[1]
    $files = Get-ChildItem $pack -File | Where-Object Name -match '^(LICENSE|THIRD-?PARTY-?NOTICES)'
    if (-not $files) { throw "No licence files in $pack" }
    $files | ForEach-Object { Copy-Item $_.FullName "$folder\licences\dotnet-$short-$($_.BaseName).txt" }
}

Compress-Archive $folder $zip
Get-ChildItem $folder -Recurse -File | Select-Object @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 2) } }, FullName | Format-Table -AutoSize | Out-String -Width 200
"$zip  $([math]::Round((Get-Item $zip).Length / 1MB, 1)) MB"
"SHA-256: $((Get-FileHash $zip).Hash)"
