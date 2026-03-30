# 🚀 Настройка и запуск AR Embroidery

## ✅ Проверка работоспособности (выполнено)

**Бэкенд проверен:**
- ✅ Все зависимости установлены
- ✅ Сервер запускается на порту 8000
- ✅ Health check: `{"status":"ok"}`
- ✅ Тесты API пройдены (segmentation + try-on)

**API эндпоинты:**
- `GET http://localhost:8000/health` — проверка сервера
- `POST http://localhost:8000/api/segment` — сегментация изображения
- `POST http://localhost:8000/api/try-on` — наложение вышивки
- `GET http://localhost:8000/docs` — Swagger UI документация

---

## 📁 Структура проекта

```
C:\projects\ARprimerka\
├── backend/              # FastAPI сервер
│   ├── app/
│   │   ├── main.py       # API эндпоинты
│   │   └── services/
│   │       └── segmentation.py  # MediaPipe
│   ├── venv/             # Виртуальное окружение
│   ├── requirements.txt
│   ├── test_api.py       # Тесты
│   └── start-backend.bat # Быстрый запуск
├── mobile-app/           # Unity проект
│   └── Assets/
│       ├── Scenes/
│       │   └── MainScene.unity    # Готовая сцена
│       └── Scripts/
│           ├── AR/
│           │   ├── ARCameraController.cs
│           │   └── EmbroideryOverlay.cs
│           ├── Network/
│           │   └── ApiManager.cs
│           └── AppInitializer.cs
└── next-steps.txt        # Этот файл
```

---

## 🎯 Настройка Unity сцены

### Вариант 1: Использовать готовую сцену

1. **Открыть Unity Hub**
2. **Add → Add folder from disk**
3. Выбрать папку: `C:\projects\ARprimerka\mobile-app\`
4. Открыть проект
5. **Assets → Scenes → MainScene.unity** — дважды кликнуть для открытия

### Вариант 2: Создать сцену вручную

Если сцена не открылась:

#### 1. Создать сцену
```
File → New Scene → Basic (Built-in)
File → Save As → Assets/Scenes/MainScene.unity
```

#### 2. Настроить Main Camera
- Выбрать **Main Camera** в иерархии
- Добавить компонент: **Add Component → ARCameraController**
- Настройки:
  - `Capture Interval`: 0.5
  - `Target Width`: 640
  - `Target Height`: 480
  - `Show Debug Info`: ✓

#### 3. Создать GameManager
- `GameObject → Create Empty` → переименовать в **GameManager**
- Добавить компонент: **Add Component → ApiManager**
- Настройки:
  - `Base URL`: `http://localhost:8000` (для ПК)
  - `Base URL`: `http://<IP_ПК>:8000` (для телефона)

#### 4. Создать OverlayManager
- `GameObject → Create Empty` → переименовать в **OverlayManager**
- Добавить компонент: **Add Component → EmbroideryOverlay**
- Настройки:
  - `Embroidery Texture`: перетащить PNG вышивки
  - `Embroidery Scale`: 1.0
  - `Embroidery Offset`: (0, 0)
  - `Camera Controller`: перетащить Main Camera
  - `Api Manager`: перетащить GameManager

#### 5. Создать UI Canvas
- `GameObject → UI → Canvas`
- На Canvas добавить **AppInitializer**
- В Canvas создать Panel (LoadingPanel):
  - `Right-click Canvas → UI → Panel`
  - Цвет: чёрный с прозрачностью
- В Panel создать Text:
  - `Right-click Panel → UI → Text`
  - Текст: "Connecting to server..."
- Настроить AppInitializer:
  - `Server URL`: http://localhost:8000
  - `Connection Timeout`: 5
  - `Loading Panel`: перетащить Panel
  - `Status Text`: перетащить Text

---

## 📦 Установка Newtonsoft.Json

**Обязательно!** Без этого API не работает:

1. `Window → Package Manager`
2. Нажать **+** (слева вверху)
3. **Add package by name**
4. Ввести: `com.unity.nuget.newtonsoft-json`
5. Version: `3.2.1` (или новее)
6. Нажать **Add**

---

## ▶️ Запуск проекта

### 1. Запустить бэкенд

**Способ 1: Через .bat**
```cmd
cd C:\projects\ARprimerka
start-backend.bat
```

**Способ 2: Вручную**
```cmd
cd C:\projects\ARprimerka\backend
venv\Scripts\activate
python -m uvicorn app.main:app --host 0.0.0.0 --port 8000 --reload
```

**Проверка:**
- Открыть браузер: http://localhost:8000/health
- Должно вернуться: `{"status":"ok"}`

### 2. Запустить Unity

1. Открыть сцену **MainScene**
2. Нажать **Play** (треугольник вверху)
3. Проверить Console на ошибки

**Ожидаемое поведение:**
- Появится окно "Connecting to server..."
- Через 1-2 секунды: "Connected! Starting AR..."
- В левом верхнем углу: FPS, Resolution, Processing status

---

## 🔧 Настройка для телефона (Android)

### 1. Узнать IP компьютера

```cmd
ipconfig
```
Запомните IPv4 адрес (например, `192.168.1.100`)

### 2. Настроить ApiManager

В Unity:
- Выбрать **GameManager**
- В ApiManager изменить `Base URL`:
  - Было: `http://localhost:8000`
  - Стало: `http://192.168.1.100:8000`

### 3. Открыть порт в брандмауэре

**Панель управления → Брандмауэр → Дополнительные параметры:**
- Inbound Rules → New Rule
- Port → TCP → 8000
- Allow the connection
- Name: "FastAPI AR Embroidery"

### 4. Настройки Player Settings

```
Edit → Project Settings → Player
```

**Android:**
- Other Settings → Configuration:
  - Target SDK Version: Android 10.0 (API level 29)
  - Minimum API Level: Android 7.0 (API level 24)
- Publishing Settings:
  - ✓ Create new keystore (если нет)

**Internet Access:**
- Other Settings → Internet Access: **Auto**

**Camera Usage Description:**
- Other Settings → Camera Usage Description:
  - "AR примерка требует доступ к камере"

### 5. Сборка APK

```
File → Build Settings
```

1. Platform: **Android**
2. **Switch Platform** (если не выбрано)
3. **Build And Run**
4. Выбрать папку для APK
5. Дождаться сборки

### 6. Установка на телефон

1. Передать APK на телефон
2. Настройки → Безопасность → **Неизвестные источники**: ✓
3. Установить APK
4. Запустить приложение

---

## 🧪 Тестирование

### Тест 1: Проверка API без Unity

```cmd
cd C:\projects\ARprimerka\backend
venv\Scripts\activate
python test_api.py
```

**Ожидаемый результат:**
```
✓ Server is available
✓ Segmentation successful!
✓ Try-on successful!
All tests completed!
```

### Тест 2: Unity Play Mode

1. Открыть MainScene в Unity
2. Нажать **Play**
3. Проверить Console:
   - Нет ли ошибок красным
   - Должно быть: "Segmentation received. BBox: [...]"

### Тест 3: Проверка на телефоне

1. Запустить приложение на телефоне
2. Навести камеру на человека
3. Проверить логи (Logcat или Unity Remote)

---

## ⚠️ Возможные проблемы

### "Server not available" в Unity

**Причины:**
1. Бэкенд не запущен
2. Неверный URL (localhost вместо IP для телефона)
3. Порт 8000 заблокирован брандмауэром

**Решение:**
```cmd
# Проверить сервер
curl http://localhost:8000/health

# Проверить IP
ipconfig

# Открыть порт
netsh advfirewall firewall add rule name="FastAPI" dir=in action=allow protocol=TCP localport=8000
```

### Ошибки компиляции в Unity

**Newtonsoft.Json не найден:**
- Установить через Package Manager (см. выше)

**Script compilation error:**
- Проверить, что все скрипты в папке Assets/Scripts/
- Переоткрыть Unity

### MediaPipe не находит человека

**Причины:**
- Плохое освещение
- Человек слишком далеко/близко
- Фон сливается с одеждой

**Решение:**
- Улучшить освещение
- Встать на расстояние 1-2 метра от камеры
- Использовать контрастную одежду

### CORS ошибки

**Проверка в main.py:**
```python
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # Должно быть "*"
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)
```

---

## 📚 Документация

- **Swagger UI**: http://localhost:8000/docs
- **README.md**: общая информация о проекте
- **mobile-app/README_UNITY.md**: детальная настройка Unity

---

## 💡 Советы для диплома

### Глава 2 (Архитектура):
- Сохранить схему из README.md
- Описать выбор MediaPipe vs YOLO (скорость vs точность)

### Глава 3 (Реализация):
- Скриншоты Unity сцены (Hierarchy, Inspector)
- Листинги ключевых скриптов (ARCameraController, ApiManager)

### Глава 4 (Эксперименты):
- Замеры FPS (в ARCameraController есть `showDebugInfo`)
- Точность сегментации (IoU метрика)
- User testing: 10 человек, оценка 1-5

---

**Последнее обновление:** 31 марта 2026
**Статус:** Бэкенд ✅, Скрипты ✅, Сцена ✅
