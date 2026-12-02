@echo off

REM Every step stops the bootstrap when it fails, so the real error is the last thing printed.

dotnet build .\engine\BlowoutTeamSoft\Compilation.Module\BlowoutTeamSoft.Compilation.Module.csproj --configuration Blowout_Source2_Debug
if errorlevel 1 ( echo. & echo Bootstrap failed at step: build BCompiler & exit /b 1 )

.\engine\BlowoutTeamSoft\Compilation.Module\bin\BCompiler.exe precompile --compilation-mode Force
if errorlevel 1 ( echo. & echo Bootstrap failed at step: BCompiler precompile & exit /b 1 )

.\engine\BlowoutTeamSoft\Compilation.Module\bin\BCompiler.exe compile_abi --compile-filter "BlowoutTeamSoft.*" --out-directory ".\engine\BlowoutTeamSoft\Sdk\GeneratedNative" --expose-errors true --compilation-mode Force
if errorlevel 1 ( echo. & echo Bootstrap failed at step: BCompiler compile_abi & exit /b 1 )

.\engine\BlowoutTeamSoft\Compilation.Module\bin\BCompiler.exe compilation --compile-filter "BlowoutTeamSoft.*" --compile-abi false --out-directory "BGenerated" --rel-proj-src true --expose-errors true --compilation-mode Force
if errorlevel 1 ( echo. & echo Bootstrap failed at step: BCompiler compilation & exit /b 1 )

dotnet run --project .\engine\Tools\SboxBuild\SboxBuild.csproj -- build --config Developer
if errorlevel 1 ( echo. & echo Bootstrap failed at step: SboxBuild build - managed engine & exit /b 1 )

.\engine\BlowoutTeamSoft\Compilation.Module\bin\BCompiler.exe post_compilation --compile-filter "BlowoutTeamSoft.*" --root-directory "game/bin/managed" --compile-method "target-dir" --compilation-mode Force --expose-errors
if errorlevel 1 ( echo. & echo Bootstrap failed at step: BCompiler post_compilation & exit /b 1 )

dotnet run --project .\engine\Tools\SboxBuild\SboxBuild.csproj -- build-shaders
if errorlevel 1 ( echo. & echo Bootstrap failed at step: SboxBuild build-shaders & exit /b 1 )

dotnet run --project .\engine\Tools\SboxBuild\SboxBuild.csproj -- build-content
if errorlevel 1 ( echo. & echo Bootstrap failed at step: SboxBuild build-content & exit /b 1 )