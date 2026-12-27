@echo off
setlocal
rem Baut yoga.exe (Kommandozeile) und YogaPanel.exe (App) mit dem in Windows enthaltenen C#-Compiler.
rem Resources: neutral (English) is embedded; zh-Hans and de are built as satellite assemblies.
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set ROOT=%~dp0
set S=%ROOT%src
set R=%S%\Resources
set ICO=%ROOT%assets\app.ico
set OBJ=%TEMP%\yoga-panel-build-%RANDOM%
if not exist "%OBJ%" mkdir "%OBJ%"

rem .resx -> .resources with a small helper built on the framework's ResXResourceReader.
"%CSC%" /nologo /out:"%OBJ%\ResxToResources.exe" /r:System.Windows.Forms.dll "%ROOT%tools\ResxToResources.cs" || exit /b 1
"%OBJ%\ResxToResources.exe" "%R%\Strings.resx" "%OBJ%\Strings.resources" || exit /b 1
"%OBJ%\ResxToResources.exe" "%R%\Strings.zh-Hans.resx" "%OBJ%\Strings.zh-Hans.resources" || exit /b 1
"%OBJ%\ResxToResources.exe" "%R%\Strings.de.resx" "%OBJ%\Strings.de.resources" || exit /b 1

"%CSC%" /nologo /optimize+ /platform:x64 /target:exe /codepage:65001 /out:"%ROOT%yoga.exe" /win32icon:"%ICO%" /resource:"%OBJ%\Strings.resources",YogaTool.Resources.Strings.resources /r:System.Management.dll /r:System.Core.dll "%S%\Native.cs" "%S%\Sampler.cs" "%S%\Program.cs" "%S%\Resources\L.cs" || exit /b 1
"%CSC%" /nologo /optimize+ /platform:x64 /target:winexe /codepage:65001 /out:"%ROOT%YogaPanel.exe" /win32icon:"%ICO%" /resource:"%ICO%",app.ico /resource:"%OBJ%\Strings.resources",YogaTool.Resources.Strings.resources /r:System.Management.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "%S%\Native.cs" "%S%\Sampler.cs" "%S%\Panel\*.cs" "%S%\Resources\L.cs" || exit /b 1

rem Satellite assemblies: <culture>\<assembly>.resources.dll with that culture's resources.
if not exist "%ROOT%zh-Hans" mkdir "%ROOT%zh-Hans"
"%CSC%" /nologo /target:library /out:"%ROOT%zh-Hans\yoga.resources.dll" /define:ZH_HANS /resource:"%OBJ%\Strings.zh-Hans.resources",YogaTool.Resources.Strings.zh-Hans.resources "%R%\SatelliteInfo.cs" || exit /b 1
"%CSC%" /nologo /target:library /out:"%ROOT%zh-Hans\YogaPanel.resources.dll" /define:ZH_HANS /resource:"%OBJ%\Strings.zh-Hans.resources",YogaTool.Resources.Strings.zh-Hans.resources "%R%\SatelliteInfo.cs" || exit /b 1
if not exist "%ROOT%de" mkdir "%ROOT%de"
"%CSC%" /nologo /target:library /out:"%ROOT%de\yoga.resources.dll" /define:DE /resource:"%OBJ%\Strings.de.resources",YogaTool.Resources.Strings.de.resources "%R%\SatelliteInfo.cs" || exit /b 1
"%CSC%" /nologo /target:library /out:"%ROOT%de\YogaPanel.resources.dll" /define:DE /resource:"%OBJ%\Strings.de.resources",YogaTool.Resources.Strings.de.resources "%R%\SatelliteInfo.cs" || exit /b 1

rd /s /q "%OBJ%"
endlocal
