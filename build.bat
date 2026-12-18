@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set DG=C:\Program Files (x86)\Steam\steamapps\common\Duck Game
set MOD=%APPDATA%\DuckGame\Mods\SlooposContentMod
set GRAPHICS=C:\WINDOWS\Microsoft.Net\assembly\GAC_32\Microsoft.Xna.Framework.Graphics\v4.0_4.0.0.0__842cf8be1de50553

"%CSC%" -nologo -target:library -platform:anycpu ^
  -out:"%MOD%\SlooposContentMod.dll" ^
  -r:"%DG%\DuckGame.exe" ^
  -r:"%MOD%\0Harmony.dll" ^
  -r:"%GRAPHICS%\Microsoft.Xna.Framework.Graphics.dll" ^
  -r:System.dll -r:System.Core.dll -codepage:65001 ^
  -recurse:"%~dp0src\*.cs"