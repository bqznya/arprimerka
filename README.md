# AR Embroidery Try-On 🧵

Real-time AR приложение для примерки вышивки на одежду через камеру.

## Архитектура

```
┌─────────────┐      ┌──────────────────┐      ┌─────────────────┐
│   Unity     │ ────▶│   FastAPI        │─────▶│   MediaPipe     │
│   Camera    │      │   Backend        │      │   Segmentation  │
│   (AR)      │ ◀────│   (Python)       │◀─────│                 │
└─────────────┘      └──────────────────┘      └─────────────────┘
```

## Быстрый старт

### 1. Запуск бэкенда

```bash
cd backend

# Создание виртуального окружения
python -m venv venv
venv\Scripts\activate  # Windows
# source venv/bin/activate  # Linux/Mac

# Установка зависимостей
pip install -r requirements.txt

# Запуск сервера
python -m uvicorn app.main:app --host 0.0.0.0 --port 8000 --reload
```

Сервер доступен по адресу: `http://localhost:8000`

**API Endpoints:**
- `GET /health` - проверка статуса
- `POST /api/segment` - сегментация кадра
- `POST /api/try-on` - наложение вышивки

### 2. Настройка Unity

1. Откройте Unity Hub → Add → Выберите папку `mobile-app/`
2. Откройте сцену `Assets/Scenes/MainScene.unity`
3. Настройте префабы:
   - **ARCamera** → добавьте скрипт `ARCameraController`
   - **GameManager** → добавьте скрипт `ApiManager`
   - **OverlayManager** → добавьте скрипт `EmbroideryOverlay`
4. В `ApiManager` укажите `Base URL`: `http://<IP_компьютера>:8000`
5. Build & Run на устройство

### 3. Тестирование через веб-камеру (PC)

Для быстрого тестирования без Unity:

```bash
# Откройте в браузере
http://localhost:8000/docs
```

Или используйте curl:

```bash
# Сегментация
curl -X POST http://localhost:8000/api/segment \
  -F "file=@test_image.jpg"
```

## Структура проекта

```
ARprimerka/
├── backend/                    # FastAPI сервер
│   ├── app/
│   │   ├── main.py            # Точка входа API
│   │   └── services/
│   │       └── segmentation.py # MediaPipe сегментация
│   └── requirements.txt
│
├── mobile-app/                 # Unity проект
│   └── Assets/
│       └── Scripts/
│           ├── AR/
│           │   ├── ARCameraController.cs
│           │   └── EmbroideryOverlay.cs
│           ├── Network/
│           │   └── ApiManager.cs
│           └── AppInitializer.cs
│
└── README.md
```

## API Specification

### POST /api/segment

**Request:** `multipart/form-data`
- `file`: изображение с камеры (PNG/JPEG)

**Response:**
```json
{
  "mask": "base64_encoded_png",
  "bbox": [x, y, width, height]
}
```

### POST /api/try-on

**Request:** `multipart/form-data`
- `file`: изображение с камеры
- `embroidery`: текстура вышивки (PNG с прозрачностью)

**Response:**
```json
{
  "result": "base64_encoded_png_with_embroidery"
}
```

## Требования

- Python 3.9+
- Unity 2022+
- Камера (веб-камера или камера устройства)

## Лицензия

Учебный проект для диплома.
