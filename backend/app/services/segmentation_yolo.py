"""
Сервис сегментации через YOLOv8 (альтернатива MediaPipe).
Более точная сегментация одежды.
"""
import numpy as np
from typing import Tuple

try:
    from ultralytics import YOLO
    YOLO_AVAILABLE = True
except ImportError:
    YOLO_AVAILABLE = False
    print("Warning: ultralytics not installed. Install with: pip install ultralytics")


def load_yolo_model():
    """Загрузить YOLO модель для сегментации."""
    if not YOLO_AVAILABLE:
        return None
    
    # Используем YOLOv8n-seg (nano - самая быстрая)
    model = YOLO("yolov8n-seg.pt")  # или "yolov8s-seg.pt" для лучшей точности
    return model


_yolo_model = None


def segment_clothing_yolo(image: np.ndarray) -> Tuple[np.ndarray, np.ndarray]:
    """
    Сегментирует изображение через YOLO и возвращает:
    - mask: бинарная маска человека (H, W)
    - bbox: bounding box области груди [x, y, w, h]

    Args:
        image: RGB изображение (H, W, 3)

    Returns:
        mask, bbox
    """
    global _yolo_model
    
    if _yolo_model is None:
        _yolo_model = load_yolo_model()
    
    if _yolo_model is None:
        # Fallback на MediaPipe
        from app.services.segmentation import segment_clothing
        return segment_clothing(image)

    h, w = image.shape[:2]

    # Запуск инференса
    results = _yolo_model(image, verbose=False, conf=0.5)
    
    if len(results) == 0 or results[0].masks is None:
        # Если человек не найден - возвращаем пустую маску
        return np.zeros((h, w), dtype=np.uint8), np.array([w // 4, h // 4, w // 2, h // 2])

    # Получаем маску человека (класс 0 - person)
    mask = results[0].masks.data[0].cpu().numpy()  # (H, W)
    mask = (mask > 0.5).astype(np.uint8) * 255
    
    # Находим bbox для каждой detected person
    boxes = results[0].boxes
    if len(boxes) == 0:
        return np.zeros((h, w), dtype=np.uint8), np.array([w // 4, h // 4, w // 2, h // 2])
    
    # Берём первого человека с наибольшей уверенностью
    best_idx = 0
    for i, cls in enumerate(boxes.cls):
        if int(cls) == 0:  # person
            best_idx = i
            break
    
    # BBox в формате [x1, y1, x2, y2]
    x1, y1, x2, y2 = boxes.xyxy[best_idx].cpu().numpy()
    
    # Конвертируем в [x, y, w, h]
    bbox_width = x2 - x1
    bbox_height = y2 - y1
    
    # Область груди (как в MediaPipe версии)
    chest_x = int(x1 + bbox_width * 0.25)
    chest_y = int(y1 + bbox_height * 0.15)
    chest_w = int(bbox_width * 0.5)
    chest_h = int(bbox_height * 0.30)
    
    return mask, np.array([chest_x, chest_y, chest_w, chest_h])


def compare_models(image: np.ndarray):
    """Сравнить MediaPipe и YOLO на одном изображении."""
    from app.services.segmentation import segment_clothing as mp_segment
    
    # MediaPipe
    mp_mask, mp_bbox = mp_segment(image)
    
    # YOLO
    yolo_mask, yolo_bbox = segment_clothing_yolo(image)
    
    print(f"MediaPipe bbox: {mp_bbox}")
    print(f"YOLO bbox: {yolo_bbox}")
    
    return mp_mask, mp_bbox, yolo_mask, yolo_bbox
