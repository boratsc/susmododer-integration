# setup-dev.ps1
# Kopiuje opcjonalne interop assembly z Among Us do libs/
# (do developmentu - build używa NuGet BepInEx.Unity.IL2CPP)
#
# Użycie: .\scripts\setup-dev.ps1 [-AmongUsPath "C:\...\Among Us"]

param(
    [string]$AmongUsPath = ""
)

# Auto-detekcja Among Us (Steam)
if (-not $AmongUsPath) {
    $steamDefault = "C:\Program Files (x86)\Steam\steamapps\common\Among Us"
    if (Test-Path $steamDefault) {
        $AmongUsPath = $steamDefault
        Write-Host "Auto-detected Steam Among Us: $AmongUsPath" -ForegroundColor Green
    }
}

# Auto-detekcja Among Us (Epic)
if (-not $AmongUsPath) {
    $epicDefault = "C:\Program Files\Epic Games\AmongUs"
    if (Test-Path $epicDefault) {
        $AmongUsPath = $epicDefault
        Write-Host "Auto-detected Epic Among Us: $AmongUsPath" -ForegroundColor Green
    }
}

if (-not $AmongUsPath) {
    Write-Host "ERROR: Nie znaleziono Among Us." -ForegroundColor Red
    Write-Host "Podaj sciezke: .\scripts\setup-dev.ps1 -AmongUsPath 'C:\...\Among Us'" -ForegroundColor Yellow
    exit 1
}

$libsDir = Join-Path $PSScriptRoot "..\libs"
if (-not (Test-Path $libsDir)) {
    New-Item -ItemType Directory -Path $libsDir -Force | Out-Null
}

# Opcjonalne interop assembly (do kompilacji z referencjami do typów gry)
$optionalFiles = @(
    @{Source = "BepInEx\interop\Assembly-CSharp.dll";  Dest = "Assembly-CSharp.dll" },
    @{Source = "BepInEx\interop\UnityEngine.CoreModule.dll"; Dest = "UnityEngine.CoreModule.dll" }
)

$copied = 0
$missing = 0

foreach ($file in $optionalFiles) {
    $src = Join-Path $AmongUsPath $file.Source
    $dst = Join-Path $libsDir $file.Dest

    if (Test-Path $src) {
        Copy-Item $src $dst -Force
        Write-Host "  COPIED: $($file.Dest)" -ForegroundColor Green
        $copied++
    } else {
        Write-Host "  MISSING: $($file.Source)" -ForegroundColor Yellow
        Write-Host "    (Uruchom Among Us raz z BepInEx aby wygenerowac interop assembly)" -ForegroundColor DarkYellow
        $missing++
    }
}

Write-Host ""
Write-Host "Summary: $copied copied, $missing missing" -ForegroundColor $(if ($missing -eq 0) { "Green" } else { "Yellow" })
Write-Host ""
Write-Host "Build (NuGet-based, BepInEx 6 BE):" -ForegroundColor Cyan
Write-Host "  dotnet restore" -ForegroundColor White
Write-Host "  dotnet build" -ForegroundColor White
Write-Host ""
Write-Host "Build with game interop references:" -ForegroundColor Cyan
Write-Host "  dotnet build -p:AmongUsPath=`"$AmongUsPath`"" -ForegroundColor White
Write-Host ""
Write-Host "Copy to game:" -ForegroundColor Cyan
Write-Host "  copy src\SUSModder.Integration\bin\Debug\net6.0\SUSModder.Integration.dll BepInEx\plugins\" -ForegroundColor White
