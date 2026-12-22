@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Hutech Store - Thuc hanh thiet ke Web

if not exist "src\NexTechStore\NexTechStore.csproj" (
    echo [LOI] Khong tim thay project.
    echo Hay dat file nay o thu muc goc cua ma nguon, canh file NexTechStore.sln, roi chay lai.
    pause
    exit /b 1
)

echo Thu muc chay: %CD%
echo Neu duong dan co dau tieng Viet hoac qua dai, hay giai nen ma nguon vao thu muc ngan khong dau, vi du C:\HutechStore, roi chay lai.
echo.
set "PATH=%PATH%;%ProgramFiles%\dotnet"
dotnet --list-sdks 2>nul | findstr /b "10." >nul
if errorlevel 1 (
    echo May chua co .NET 10 SDK. Dang cai tu dong bang winget...
    where winget >nul 2>&1
    if errorlevel 1 (
        echo [LOI] May khong co winget de cai tu dong.
        echo Dang mo trang tai .NET 10 SDK, cai xong thi chay lai file nay.
        start "" "https://dotnet.microsoft.com/download/dotnet/10.0"
        pause
        exit /b 1
    )
    winget install --id Microsoft.DotNet.SDK.10 -e --silent --accept-package-agreements --accept-source-agreements
    set "PATH=%PATH%;%ProgramFiles%\dotnet"
    dotnet --list-sdks 2>nul | findstr /b "10." >nul
    if errorlevel 1 (
        echo [LOI] Cai .NET 10 SDK chua thanh cong.
        echo Dang mo trang tai .NET 10 SDK, cai xong thi chay lai file nay.
        start "" "https://dotnet.microsoft.com/download/dotnet/10.0"
        pause
        exit /b 1
    )
)

netstat -ano | findstr /r /c:":5000 .*LISTENING" >nul
if not errorlevel 1 (
    echo [LOI] Cong 5000 dang duoc chuong trinh khac su dung.
    echo Hay tat chuong trinh do roi chay lai file nay.
    echo Neu Hutech Store da chay san, mo trinh duyet vao http://localhost:5000
    pause
    exit /b 1
)

echo Dang khoi dong Hutech Store...
echo Lan chay dau tien can tai goi va bien dich, co the mat vai phut.
echo Trinh duyet se tu mo http://localhost:5000 khi web san sang.
echo Muon dung web: bam Ctrl+C trong cua so nay.
echo.

start "" /min powershell -NoProfile -WindowStyle Hidden -Command "for ($i = 0; $i -lt 300; $i++) { try { Invoke-WebRequest -UseBasicParsing 'http://localhost:5000' -TimeoutSec 2 | Out-Null; Start-Process 'http://localhost:5000'; break } catch { Start-Sleep -Seconds 2 } }"

dotnet run --project src\NexTechStore --urls http://localhost:5000

echo.
echo Web da dung. Neu co loi, chup lai noi dung phia tren.
pause
