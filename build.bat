@echo off
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo .NET Framework 4.0 Compiler wurde nicht gefunden!
    pause
    exit /b 1
)

echo [1/2] Erzeuge ClawPad.ico ...
"%CSC%" /nologo /r:System.Drawing.dll /out:MakeIcon.exe MakeIcon.cs
if errorlevel 1 goto err
MakeIcon.exe
if errorlevel 1 goto err
del MakeIcon.exe

echo [2/2] Kompiliere ClawPad.exe mit Icon ...
"%CSC%" /nologo /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /win32icon:ClawPad.ico /out:ClawPad.exe ClawPad.cs
if errorlevel 1 goto err

echo Fertig! Starte jetzt ClawPad.exe.
pause
exit /b 0

:err
echo Fehler beim Kompilieren!
pause