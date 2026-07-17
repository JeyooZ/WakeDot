@echo off
REM ============================================================
REM  Build AntiLock.cs -> AntiLock.exe
REM  Uses the built-in .NET Framework compiler. No SDK needed.
REM ============================================================

set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set REFS=C:\Windows\Microsoft.NET\Framework64\v4.0.30319

if not exist "%CSC%" (
  echo [ERROR] csc.exe not found: %CSC%
  pause
  exit /b 1
)

"%CSC%" /nologo /target:winexe /platform:anycpu ^
  /reference:"%REFS%\System.Windows.Forms.dll" ^
  /reference:"%REFS%\System.Drawing.dll" ^
  /out:AntiLock.exe AntiLock.cs

if errorlevel 1 (
  echo [ERROR] Build failed.
  pause
  exit /b 1
)

echo.
echo [OK] AntiLock.exe generated. Double-click it to run.
pause
