@echo off
setlocal
cd /d "%~dp0"

echo ==========================================
echo  CHAPTER API - Inicializador
echo ==========================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo .NET SDK nao encontrado.
    echo Instale o .NET 10 SDK:
    echo https://dotnet.microsoft.com/pt-br/download/dotnet/10.0
    pause
    exit /b 1
)

REM SQL Server Express local. Ajuste apenas se sua instancia tiver outro nome.
set "ConnectionStrings__DefaultConnection=Server=localhost\SQLEXPRESS;Database=Chapter;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
set "Jwt__Issuer=ChapterApi"
set "Jwt__Audience=ChapterApiClient"
set "Jwt__ExpirationMinutes=60"

REM Gera uma chave aleatoria somente para esta execucao. Nao e gravada no repositorio.
for /f "usebackq delims=" %%K in (`powershell -NoProfile -Command "$rng=[Security.Cryptography.RandomNumberGenerator]::Create(); $b=New-Object byte[] 48; $rng.GetBytes($b); $rng.Dispose(); [Convert]::ToBase64String($b)"`) do set "Jwt__Key=%%K"

if not defined Jwt__Key (
    echo Nao foi possivel gerar a chave JWT.
    pause
    exit /b 1
)

echo Restaurando dependencias...
dotnet restore
if errorlevel 1 goto erro

echo.
echo Iniciando Chapter API...
echo Swagger: http://localhost:5080/swagger
echo.
dotnet run --launch-profile ChapterApi
goto fim

:erro
echo.
echo Falha ao restaurar dependencias. Confira a internet e tente novamente.
pause
exit /b 1

:fim
pause
