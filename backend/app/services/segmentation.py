"""
Сервис сегментации через MediaPipe Selfie Segmentation.
Выделяет область человека для наложения вышивки.
"""
import numpy as np
import mediapipe as mp
import cv2
from typing import Tuple

# Инициализация MediaPipe
mp_selfie_segmentation = mp.solutions.selfie_segmentation


def segment_clothing(image: np.ndarray) -> Tuple[np.ndarray, np.ndarray]:
    """
    Сегментирует изображение и возвращает:
    - mask: бинарная маска человека (H, W)
    - bbox: bounding box области груди [x, y, w, h]
    
    Args:
        image: RGB изображение (H, W, 3)
    
    Returns:
        mask, bbox
    """
    h, w = image.shape[:2]
    
    with mp_selfie_segmentation.SelfieSegmentation(
        model_selection=1  # 0 - general, 1 - landscape (лучше качество)
    ) as selfie_segmentation:
        # Конвертация в формат MediaPipe (BGR)
        image_bgr = cv2.cvtColor(image, cv2.COLOR_RGB2BGR)
        
        results = selfie_segmentation.process(image_bgr)
        
        if results.segmentation_mask is None:
            # Если сегментация не удалась - возвращаем пустую маску
            return np.zeros((h, w), dtype=np.uint8), np.array([0, 0, 0, 0])
        
        # Бинарная маска
        mask = (results.segmentation_mask > 0.5).astype(np.uint8) * 255
        
        # Поиск области груди (верхняя половина тела, центр)
        bbox = find_chest_bbox(mask, h, w)
    
    return mask, bbox


def find_chest_bbox(mask: np.ndarray, h: int, w: int) -> np.ndarray:
    """
    Находит bounding box области груди для наложения вышивки.
    Вышивка обычно располагается в верхней части торса по центру.
    """
    # Находим все точки маски
    coords = np.column_stack(np.where(mask > 0))
    
    if len(coords) == 0:
        return np.array([w // 4, h // 4, w // 2, h // 2])
    
    # Границы человека
    y_min, x_min = coords.min(axis=0)
    y_max, x_max = coords.max(axis=0)
    
    # Область груди: верхняя треть тела, центр по горизонтали
    chest_y_start = y_min + (y_max - y_min) * 0.15
    chest_y_end = y_min + (y_max - y_min) * 0.45
    chest_x_start = x_min + (x_max - x_min) * 0.25
    chest_x_end = x_min + (x_max - x_min) * 0.75
    
    return np.array([
        int(chest_x_start),
        int(chest_y_start),
        int(chest_x_end - chest_x_start),
        int(chest_y_end - chest_y_start)
    ])
