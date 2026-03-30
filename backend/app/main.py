"""
FastAPI сервер для AR-примерки вышивки.
Эндпоинт сегментации одежды через MediaPipe.
"""
import io
import base64
from fastapi import FastAPI, UploadFile, File, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from PIL import Image
import numpy as np

from app.services.segmentation import segment_clothing

app = FastAPI(title="AR Embroidery API", version="1.0")

# CORS для Unity
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/health")
async def health_check():
    return {"status": "ok", "model": "mediapipe"}


@app.get("/api/models")
async def get_models():
    """Доступные модели сегментации."""
    from app.services.segmentation_yolo import YOLO_AVAILABLE
    return {
        "available": ["mediapipe", "yolo"] if YOLO_AVAILABLE else ["mediapipe"],
        "current": "mediapipe"
    }


@app.post("/api/segment")
async def segment_endpoint(file: UploadFile = File(...)):
    """
    Принимает изображение с камеры Unity.
    Возвращает:
    - mask: base64 PNG маска сегментации
    - bbox: координаты области [x, y, w, h] для 640x480
    """
    try:
        # Чтение изображения
        contents = await file.read()
        image = Image.open(io.BytesIO(contents)).convert("RGB")
        original_size = image.size  # (width, height)
        image_np = np.array(image)

        # Сегментация через MediaPipe
        mask, bbox = segment_clothing(image_np)

        # Нормализация bbox к 640x480
        scale_x = 640 / original_size[0]
        scale_y = 480 / original_size[1]
        bbox[0] = int(bbox[0] * scale_x)  # x
        bbox[1] = int(bbox[1] * scale_y)  # y
        bbox[2] = int(bbox[2] * scale_x)  # w
        bbox[3] = int(bbox[3] * scale_y)  # h

        # Сохранение маски в base64
        mask_image = Image.fromarray(mask.astype(np.uint8))
        buffer = io.BytesIO()
        mask_image.save(buffer, format="PNG")
        mask_base64 = base64.b64encode(buffer.getvalue()).decode()
        
        return {
            "mask": mask_base64,
            "bbox": bbox.tolist() if hasattr(bbox, "tolist") else bbox
        }
        
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/try-on")
async def try_on_endpoint(
    file: UploadFile = File(...),
    embroidery: UploadFile = File(...)
):
    """
    Принимает изображение с камеры и вышивку.
    Возвращает изображение с наложенной вышивкой.
    """
    try:
        # Чтение изображений
        contents = await file.read()
        image = Image.open(io.BytesIO(contents)).convert("RGB")
        image_np = np.array(image)
        
        embroidery_contents = await embroidery.read()
        embroidery_img = Image.open(io.BytesIO(embroidery_contents)).convert("RGBA")
        
        # Сегментация
        mask, bbox = segment_clothing(image_np)
        
        # Наложение вышивки (упрощённо - по центру bbox)
        result = apply_embroidery(image_np, embroidery_img, mask, bbox)
        
        # Сохранение результата
        result_image = Image.fromarray(result)
        buffer = io.BytesIO()
        result_image.save(buffer, format="PNG")
        result_base64 = base64.b64encode(buffer.getvalue()).decode()
        
        return {"result": result_base64}
        
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


def apply_embroidery(image, embroidery, mask, bbox):
    """
    Накладывает вышивку на изображение.
    """
    x, y, w, h = [int(v) for v in bbox]
    result = image.copy()
    
    # Проверка на валидный bbox
    if w <= 0 or h <= 0 or x < 0 or y < 0:
        # Если bbox невалидный — накладываем в центр
        h_img, w_img = image.shape[:2]
        w, h = 100, 100
        x, y = w_img // 2 - 50, h_img // 2 - 50
    
    # Ресайз вышивки под область
    embroidery_resized = embroidery.resize((max(1, w), max(1, h)), Image.Resampling.LANCZOS)
    
    # Проверка границ изображения
    x = max(0, min(x, image.shape[1] - 1))
    y = max(0, min(y, image.shape[0] - 1))
    w = min(w, image.shape[1] - x)
    h = min(h, image.shape[0] - y)
    
    if w <= 0 or h <= 0:
        return result
    
    # Область наложения
    roi = result[y:y+h, x:x+w]
    
    # Альфа-блендинг
    if embroidery_resized.mode == 'RGBA':
        alpha = embroidery_resized.split()[-1]
        alpha_np = np.array(alpha)[:, :, np.newaxis] / 255.0
        embroidery_rgb = np.array(embroidery_resized.convert("RGB"))
        
        blended = roi * (1 - alpha_np) + embroidery_rgb * alpha_np
        result[y:y+h, x:x+w] = blended.astype(np.uint8)
    
    return result


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)
