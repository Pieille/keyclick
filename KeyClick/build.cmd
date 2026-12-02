@echo off
rem Builds KeyClick.exe using the C# compiler that ships with Windows itself.
rem No Visual Studio or .NET SDK installation is required.

setlocal

set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo Could not find csc.exe. Install Visual Studio or the .NET SDK instead.
    exit /b 1
)

"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /langversion:5 ^
    /out:KeyClick.exe ^
    /resource:Resources\typewriter.wav,KeyClick.typewriter.wav ^
    Program.cs KeyboardHook.cs TrayContext.cs KeySound.cs Settings.cs ^
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll

if errorlevel 1 (
    echo Build failed.
    exit /b 1
)

echo Built KeyClick.exe successfully. Double-click it to start; it lives in the system tray.
endlocal
