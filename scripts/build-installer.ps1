$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $root

$msbuild = "${env:ProgramFiles}\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
if (-not (Test-Path $msbuild)) {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $installPath = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
        if ($installPath) { $msbuild = Join-Path $installPath 'MSBuild\Current\Bin\MSBuild.exe' }
    }
}
if (-not (Test-Path $msbuild)) { throw 'MSBuild не найден. Установи Visual Studio 2022 с workload «Разработка классических приложений .NET».' }

& $msbuild '.\BlackScreens.CustomHotkeys.sln' /restore /p:Configuration=Release /p:Platform='Any CPU'
if ($LASTEXITCODE -ne 0) { throw 'Сборка приложения завершилась с ошибкой.' }

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc)) { $iscc = "${env:LOCALAPPDATA}\Programs\Inno Setup 6\ISCC.exe" }
if (-not (Test-Path $iscc)) { throw 'Inno Setup 6 не найден.' }

& $iscc '.\installer\BlackScreens.CustomHotkeys.iss'
if ($LASTEXITCODE -ne 0) { throw 'Сборка установщика завершилась с ошибкой.' }
Write-Host "Готово: $root\dist\BlackScreens-CustomHotkeys-Setup-1.4.1.exe"
