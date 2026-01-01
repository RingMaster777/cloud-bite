@echo off
echo ======================================
echo CloudBite Setup Script
echo ======================================
echo.

REM Check if Docker is installed
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo X Docker is not installed. Please install Docker Desktop first.
    exit /b 1
)

REM Check if Docker Compose is installed
docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo X Docker Compose is not installed. Please install Docker Compose first.
    exit /b 1
)

echo √ Docker and Docker Compose are installed
echo.

REM Stop existing containers
echo Stopping existing containers...
docker-compose down

REM Build and start services
echo.
echo Building and starting services...
docker-compose up --build -d

REM Wait for services to be ready
echo.
echo Waiting for services to be ready...
timeout /t 10 /nobreak >nul

REM Check service status
echo.
echo Service Status:
docker-compose ps

echo.
echo ======================================
echo √ CloudBite is ready!
echo ======================================
echo.
echo Access the application:
echo   - Frontend: http://localhost:4200
echo   - API:      http://localhost:5000
echo   - Swagger:  http://localhost:5000/swagger
echo.
echo To view logs:
echo   docker-compose logs -f
echo.
echo To stop the application:
echo   docker-compose down
echo.
pause
