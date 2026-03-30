# AR Embroidery - Unity Scene Setup

## Настройка сцены в Unity

### 1. Создайте новую сцену
`File → New Scene → Basic (Built-in)`

### 2. Настройте камеру
1. Выберите **Main Camera**
2. Добавьте компонент **ARCameraController**
3. Настройки:
   - Capture Interval: `0.5`
   - Target Width: `640`
   - Target Height: `480`

### 3. Создайте GameManager
1. `GameObject → Create Empty` → переименуйте в **GameManager**
2. Добавьте компонент **ApiManager**
3. Настройки:
   - Base URL: `http://<IP_вашего_ПК>:8000`

### 4. Создайте Overlay
1. `GameObject → Create Empty` → переименуйте в **OverlayManager**
2. Добавьте компонент **EmbroideryOverlay**
3. Настройки:
   - Embroidery Texture: перетащите PNG вышивки
   - Embroidery Scale: `1.0`
   - Camera Controller: перетащите Main Camera
   - Api Manager: перетащите GameManager

### 5. Создайте UI (опционально)
1. `GameObject → UI → Canvas`
2. Добавьте **AppInitializer** на Canvas
3. Настройте UI элементы

### 6. Import Newtonsoft.Json
1. `Window → Package Manager`
2. Нажмите `+ → Add package by name`
3. Введите: `com.unity.nuget.newtonsoft-json`
4. Version: `3.2.1`

## Сборка

### Для Android:
1. `File → Build Settings → Android`
2. Switch Platform
3. Player Settings:
   - Internet Access: `Auto`
   - Camera Usage Description: "AR примерка требует доступ к камере"
4. Build And Run

### Для iOS:
1. `File → Build Settings → iOS`
2. Switch Platform
3. Player Settings:
   - Camera Usage Description: "AR примерка требует доступ к камере"
4. Build
5. Откройте в Xcode → Deploy на устройство

## Тестирование на ПК

Для быстрого тестирования без сборки:
1. Установите веб-камеру
2. В Unity нажмите Play
3. Камера будет захватывать кадры с веб-камеры
