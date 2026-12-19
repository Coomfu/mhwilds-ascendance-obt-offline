@echo off
setlocal
if not defined VSCMD_ARG_TGT_ARCH call "%~dp0..\msvc_env.cmd"
if errorlevel 1 exit /b 1
cd /d "%~dp0"
if not defined SDL3_DIR set "SDL3_DIR=%~dp0..\SDL3-3.4.22"
if not exist "%SDL3_DIR%\include\SDL3\SDL_gamepad.h" (
    echo [error] Set SDL3_DIR to the extracted SDL3 development kit. See source\BUILDING.md.
    exit /b 1
)
cl /nologo /O2 /EHsc /std:c++17 /I"%SDL3_DIR%\include" /c steam_shim.cpp /Fo:steam_shim.obj
if errorlevel 1 exit /b 1
ml64 /nologo /c trampoline.asm /Fo:trampoline.obj
if errorlevel 1 exit /b 1
link /nologo /DLL /DEF:steam_shim.def /OUT:mhws_steam_shim.dll steam_shim.obj trampoline.obj psapi.lib bcrypt.lib advapi32.lib
exit /b %errorlevel%
