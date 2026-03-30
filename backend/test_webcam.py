"""
Тест сегментации с веб-камеры.
Захватывает кадр с камеры и отправляет на сервер.
"""
import cv2
import requests
import base64
from PIL import Image
import numpy as np
import io

# Настройки
SERVER_URL = "http://localhost:8000"
CAMERA_INDEX = 0  # 0 = основная камера

def capture_and_segment():
    """Захватить кадр с камеры и отправить на сегментацию."""
    
    # Открыть камеру
    cap = cv2.VideoCapture(CAMERA_INDEX)
    
    if not cap.isOpened():
        print("❌ Не удалось открыть камеру!")
        return
    
    print("✅ Камера открыта. Нажмите 'q' для выхода, 's' для снимка.")
    
    while True:
        ret, frame = cap.read()
        if not ret:
            break
        
        # Показать кадр
        cv2.imshow('AR Embroidery - Press Q to quit, S to snapshot', frame)
        
        key = cv2.waitKey(1) & 0xFF
        
        # Выход по 'q'
        if key == ord('q'):
            break
        
        # Снимок по 's'
        if key == ord('s'):
            # Конвертация BGR → RGB
            rgb_frame = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
            
            # Сохранить в буфер
            buffer = io.BytesIO()
            Image.fromarray(rgb_frame).save(buffer, format='JPEG')
            buffer.seek(0)
            
            # Отправить на сервер
            print("📤 Отправка на сервер...")
            response = requests.post(
                f"{SERVER_URL}/api/segment",
                files={"file": ("image.jpg", buffer, "image/jpeg")}
            )
            
            if response.status_code == 200:
                result = response.json()
                print(f"✅ Сегментация успешна!")
                print(f"   BBox: {result['bbox']}")
                
                # Сохранить маску
                mask_data = base64.b64decode(result['mask'])
                mask_image = Image.open(io.BytesIO(mask_data))
                mask_image.save('test_mask_from_camera.png')
                print("   Маска сохранена: test_mask_from_camera.png")
                
                # Показать маску
                mask_cv = cv2.imread('test_mask_from_camera.png', cv2.IMREAD_GRAYSCALE)
                cv2.imshow('Segmentation Mask', mask_cv)
            else:
                print(f"❌ Ошибка: {response.status_code} - {response.text}")
    
    cap.release()
    cv2.destroyAllWindows()
    print("👋 Готово!")

if __name__ == "__main__":
    capture_and_segment()
