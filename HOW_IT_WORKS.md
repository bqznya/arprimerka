# 📖 Как работает AR Embroidery проект

## 🏗️ Архитектура

```
┌─────────────────────────────────────────────────────────────┐
│                     UNITY КЛИЕНТ                            │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  1️⃣ WebCamCapture                                          │
│     ├─ Захват видео с веб-камеры                            │
│     ├─ WebCamTexture → кадр каждый frame                    │
│     └─ Передаёт в ARCameraController                        │
│                                                             │
│  2️⃣ ARCameraController                                     │
│     ├─ Таймер: каждые 0.5 сек                               │
│     ├─ Вызывает событие OnFrameCaptured                     │
│     └─ EmbroideryOverlay подписывается на событие           │
│                                                             │
│  3️⃣ EmbroideryOverlay                                      │
│     ├─ Получает кадр                                        │
│     ├─ Если нет сегментации → отправляет на сервер          │
│     ├─ Получает маску + bbox от ApiManager                  │
│     └─ Рисует вышивку поверх bbox (GUI.DrawTexture)         │
│                                                             │
│  4️⃣ ApiManager                                             │
│     ├─ WWWForm с изображением                               │
│     ├─ POST http://localhost:8000/api/segment               │
│     └─ Возвращает:                                          │
│        • mask (base64 PNG)                                  │
│        • bbox [x, y, w, h]                                  │
│                                                             │
└─────────────────────────────────────────────────────────────┘
                          ↓↑ HTTP
┌─────────────────────────────────────────────────────────────┐
│                  FASTAPI БЭКЕНД (Python)                    │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  /api/segment                                               │
│     ├─ PIL Image → numpy array                              │
│     ├─ MediaPipe Selfie Segmentation                        │
│     ├─ Бинарная маска человека                              │
│     ├─ find_chest_bbox() → область груди                    │
│     └─ Возвращает JSON: {"mask": "...", "bbox": [...]}     │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 📍 Почему вышивка появляется именно там?

### Бэкенд определяет bbox (bounding box)

**Файл:** `backend/app/services/segmentation.py`

```python
def find_chest_bbox(mask, h, w):
    # Находим границы человека
    y_min, x_min = coords.min(axis=0)  # верхний левый угол
    y_max, x_max = coords.max(axis=0)  # нижний правый угол
    
    # Область груди:
    chest_y_start = y_min + (y_max - y_min) * 0.15  # 15% от верха
    chest_y_end   = y_min + (y_max - y_min) * 0.45  # 45% от верха
    chest_x_start = x_min + (x_max - x_min) * 0.25  # 25% от левого края
    chest_x_end   = x_min + (x_max - x_min) * 0.75  # 75% от левого края
    
    return [x_start, y_start, width, height]
```

**Итог:** Вышивка появляется в **верхней части торса** (грудь), по центру.

---

## 🎨 Как вышивка рисуется на экране

**Файл:** `mobile-app/Assets/Scripts/AR/EmbroideryOverlay.cs`

```csharp
private void OnGUI()
{
    if (!hasSegmentation) return;
    
    // Получаем bbox от сервера
    float x = currentBbox[0];
    float y = currentBbox[1];
    float w = currentBbox[2];
    float h = currentBbox[3];
    
    // Конвертируем в экранные координаты
    float screenX = x * (Screen.width / mask.width);
    float screenY = Screen.height - y * (Screen.height / mask.height);
    
    // Рисуем вышивку
    GUI.DrawTexture(
        new Rect(screenX - w/2, screenY - h/2, w, h),
        embroideryTexture
    );
}
```

---

## 🧪 Отладка

### 1. Добавить BboxDebug

1. В Hierarchy: **Create Empty** → переименовать в **BboxDebug**
2. **Add Component → BboxDebug**
3. Настроить:
   - `Overlay`: перетащить **OverlayManager**
   - `Box Color`: зелёный
   - `Show Debug Info`: ✓

### 2. Проверить Console

При запуске должно быть:
```
[WebCamCapture] Найдено камер: 1
[WebCamCapture] Запущена камера: Integrated Webcam
Segmentation received. BBox: [160, 72, 320, 240]
```

### 3. Посмотреть bbox

В правом верхнем углу появится панель:
```
┌─ BBox Debug ────────────┐
│ Has Segmentation: YES   │
│ BBox: [160, 72, 320, 240]│
│   X: 160                │
│   Y: 72                 │
│   Width: 320            │
│   Height: 240           │
│ Screen Pos: (160, 312)  │
└─────────────────────────┘
```

Зелёный прямоугольник покажет область вышивки.

---

## ⚙️ Настройки

### Изменить положение вышивки

**В EmbroideryOverlay:**
```csharp
embroideryScale: 1.5        // Увеличить/уменьшить
embroideryOffset: (0, 50)   // Сместить вниз на 50px
```

### Изменить область поиска (бэкенд)

**backend/app/services/segmentation.py:**
```python
chest_y_start = y_min + (y_max - y_min) * 0.10  # Выше
chest_y_end   = y_min + (y_max - y_min) * 0.40  # Выше
```

### Изменить частоту захвата

**В ARCameraController:**
```csharp
captureInterval: 0.2  // Чаще (5 раз в секунду)
captureInterval: 1.0  // Реже (1 раз в секунду)
```

---

## 🔍 Типичные проблемы

### Вышивка не появляется

**Причины:**
1. Нет сегментации (`Has Segmentation: NO`)
2. Бэкенд не отвечает
3. MediaPipe не находит человека

**Решение:**
- Проверить Console на ошибки
- Проверить `http://localhost:8000/health`
- Убедиться, что человек в кадре

### Вышивка не там

**Причины:**
1. Неправильный bbox от сервера
2. Масштаб маски не совпадает с экраном

**Решение:**
- Включить BboxDebug
- Проверить координаты
- Настроить `embroideryOffset`

### Лаги/тормоза

**Причины:**
1. Слишком частый захват
2. Медленный бэкенд
3. Сетевая задержка

**Решение:**
- Увеличить `captureInterval` до 1.0
- Оптимизировать MediaPipe (model_selection=0)
- Запускать бэкенд на том же ПК

---

**Готово!** 🎉
