@echo off
rem ==================================================================
rem  OficinaSystem - Demonstracao (PIM IV)
rem  Sobe o servidor (site + API) com banco em memoria e abre o app.
rem  Nao precisa de SQL Server: os dados de exemplo sao criados sozinhos.
rem ==================================================================
cd /d "%~dp0"

rem Usa o .NET instalado na pasta do usuario, se existir.
rem (Linhas simples, sem blocos com parenteses: o PATH tem "Program Files (x86)" e quebraria o bloco.)
if exist "%USERPROFILE%\.dotnet\dotnet.exe" set "DOTNET_ROOT=%USERPROFILE%\.dotnet"
if defined DOTNET_ROOT set "PATH=%DOTNET_ROOT%;%PATH%"

where dotnet >nul 2>nul
if errorlevel 1 goto semDotnet

echo [1/3] Iniciando o servidor (site + API) em http://localhost:5255 ...
start "OficinaSystem - Servidor" cmd /k dotnet run --project src\OficinaSystem.Web --launch-profile Demo

echo [2/3] Aguardando o servidor responder...
powershell -NoProfile -Command "for($i=0;$i -lt 120;$i++){try{if((Invoke-WebRequest http://localhost:5255/health -UseBasicParsing -TimeoutSec 2).StatusCode -eq 200){exit 0}}catch{}; Start-Sleep 1}; exit 1"
if errorlevel 1 (
    echo O servidor nao respondeu. Veja a janela "OficinaSystem - Servidor".
    pause
    exit /b 1
)
start "" http://localhost:5255
start "" http://localhost:5255/swagger

echo [3/3] Abrindo o aplicativo mobile (versao Windows)...
dotnet run --project src\OficinaSystem.Mobile -f net10.0-windows10.0.19041.0
if errorlevel 1 pause
exit /b 0

:semDotnet
echo O .NET 10 SDK nao foi encontrado neste computador.
echo Instale em https://dotnet.microsoft.com/download e tente de novo.
pause
exit /b 1
