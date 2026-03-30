@echo off
chcp 65001 >nul
echo ============================================
echo   AR Embroidery - Быстрый запуск бэкенда
echo ============================================
echo.

cd /d "%~dp0backend"

if not exist venv (
    echo [1/3] Создание виртуального окружения...
    python -m venv venv
)

echo [2/3] Активация виртуального окружения...
call venv\Scripts\activate.bat

if not exist "%~dp0backend\app\__pycache__" (
    echo [3/3] Установка зависимостей...
    pip install -r requirements.txt -q
)

echo.
echo ============================================
echo   Запуск сервера...
echo   API доступен: http://localhost:8000
echo   Docs: http://localhost:8000/docs
echo   Для остановки: Ctrl+C
echo ============================================
echo.

python -m uvicorn app.main:app --host 0.0.0.0 --port 8000 --reload
