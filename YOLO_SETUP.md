# 🤖 YOLO vs MediaPipe: Сравнение моделей

## 📊 Различия

| Характеристика | MediaPipe | YOLOv8 |
|---------------|-----------|--------|
| **Скорость** | ⚡ Очень быстро (30+ FPS) | 🐌 Медленнее (10-20 FPS) |
| **Точность** | 👌 Хорошо | ✅ Отлично |
| **Размер модели** | 5 MB | 50-100 MB |
| **Требования** | CPU | CPU/GPU |
| **Распознавание одежды** | Сегментация человека | Сегментация + классы |

---

## 🚀 Установка YOLO

```bash
cd C:\projects\ARprimerka\backend
venv\Scripts\activate
pip install ultralytics
```

**Проверка:**
```bash
python -c "from ultralytics import YOLO; print('YOLO установлен!')"
```

---

## 🧪 Тестирование

### 1. Быстрый тест

```bash
cd backend
venv\Scripts\activate
python test_api.py
```

### 2. Сравнение моделей

```bash
python -m app.services.segmentation_yolo
```

### 3. Проверка API

```bash
curl http://localhost:8000/api/models
```

**Ответ:**
```json
{
  "available": ["mediapipe", "yolo"],
  "current": "mediapipe"
}
```

---

## 🔄 Переключение на YOLO

### Вариант 1: Изменить код

В `main.py`:
```python
from app.services.segmentation_yolo import segment_clothing_yolo

# Заменить:
mask, bbox = segment_clothing(image_np)

# На:
mask, bbox = segment_clothing_yolo(image_np)
```

### Вариант 2: Добавить параметр в API

```python
@app.post("/api/segment")
async def segment_endpoint(
    file: UploadFile = File(...),
    model: str = "mediapipe"  # или "yolo"
):
    if model == "yolo":
        from app.services.segmentation_yolo import segment_clothing_yolo
        mask, bbox = segment_clothing_yolo(image_np)
    else:
        mask, bbox = segment_clothing(image_np)
```

---

## 📈 Когда использовать YOLO

**✅ YOLO лучше, если:**
- Нужна высокая точность сегментации
- Сложная одежда (многослойная)
- Плохое освещение
- Есть GPU для ускорения

**✅ MediaPipe лучше, если:**
- Важна скорость (реальное время)
- Мобильные устройства
- Ограниченные ресурсы
- Простая одежда (футболки)

---

## 🎯 Рекомендации для диплома

### Эксперимент 1: Точность

1. Собрать датасет: 50 фото людей в разной одежде
2. Разметить bbox одежды вручную
3. Прогнать через MediaPipe и YOLO
4. Посчитать IoU (Intersection over Union)

```
IoU = Area_overlap / (Area_MP + Area_YOLO - Area_overlap)
```

### Эксперимент 2: Скорость

1. Замерить время обработки 100 кадров
2. Посчитать FPS для каждой модели
3. Сравнить задержку (latency)

### Эксперимент 3: User Study

1. 10 участников примеряют вышивку
2. Оценивают точность (1-5)
3. Оценивают скорость работы (1-5)

---

## 📝 Выводы для диплома

**MediaPipe:**
- ✅ Быстро, работает на CPU
- ✅ Достаточно для простых случаев
- ❌ Менее точно на сложной одежде

**YOLO:**
- ✅ Высокая точность
- ✅ Распознаёт типы одежды
- ❌ Требует больше ресурсов
- ❌ Медленнее

**Рекомендация:** Использовать MediaPipe для мобильных приложений, YOLO для стационарных систем с GPU.

---

**Последнее обновление:** 31 марта 2026
