"""
Тестовый скрипт для проверки API сегментации.
Отправляет тестовое изображение и выводит результат.
"""
import requests
import base64
from PIL import Image
import io

# URL сервера
BASE_URL = "http://localhost:8000"


def create_test_image():
    """Создать тестовое изображение (заглушка)."""
    # Создаем простое изображение 640x480
    img = Image.new('RGB', (640, 480), color='blue')
    buffer = io.BytesIO()
    img.save(buffer, format='PNG')
    buffer.seek(0)
    return buffer


def test_health():
    """Проверка доступности сервера."""
    response = requests.get(f"{BASE_URL}/health")
    print(f"Health check: {response.json()}")
    return response.status_code == 200


def test_segment():
    """Тест эндпоинта сегментации."""
    print("\n=== Testing /api/segment ===")
    
    # Создаем тестовое изображение
    img_buffer = create_test_image()
    
    # Отправляем на сервер
    response = requests.post(
        f"{BASE_URL}/api/segment",
        files={"file": ("test.png", img_buffer, "image/png")}
    )
    
    if response.status_code == 200:
        data = response.json()
        print(f"✓ Segmentation successful!")
        print(f"  BBox: {data['bbox']}")
        print(f"  Mask size: {len(data['mask'])} bytes (base64)")
        
        # Сохраняем маску для проверки
        mask_data = base64.b64decode(data['mask'])
        mask_img = Image.open(io.BytesIO(mask_data))
        mask_img.save("test_mask.png")
        print(f"  Mask saved to test_mask.png")
        
        return True
    else:
        print(f"✗ Error: {response.status_code} - {response.text}")
        return False


def test_try_on():
    """Тест эндпоинта наложения вышивки."""
    print("\n=== Testing /api/try-on ===")
    
    # Создаем тестовые изображения
    img_buffer = create_test_image()
    
    # Создаем тестовую вышивку (красный круг с прозрачностью)
    embroidery = Image.new('RGBA', (100, 100), color=(0, 0, 0, 0))
    from PIL import ImageDraw
    draw = ImageDraw.Draw(embroidery)
    draw.ellipse([10, 10, 90, 90], fill=(255, 0, 0, 200))
    
    emb_buffer = io.BytesIO()
    embroidery.save(emb_buffer, format='PNG')
    emb_buffer.seek(0)
    
    # Отправляем на сервер
    response = requests.post(
        f"{BASE_URL}/api/try-on",
        files={
            "file": ("test.png", img_buffer, "image/png"),
            "embroidery": ("embroidery.png", emb_buffer, "image/png")
        }
    )
    
    if response.status_code == 200:
        data = response.json()
        print(f"✓ Try-on successful!")
        print(f"  Result size: {len(data['result'])} bytes (base64)")
        
        # Сохраняем результат
        result_data = base64.b64decode(data['result'])
        result_img = Image.open(io.BytesIO(result_data))
        result_img.save("test_result.png")
        print(f"  Result saved to test_result.png")
        
        return True
    else:
        print(f"✗ Error: {response.status_code} - {response.text}")
        return False


if __name__ == "__main__":
    print("AR Embroidery API Test")
    print("=" * 40)
    
    # Проверка доступности
    if not test_health():
        print("\n✗ Server is not available!")
        print(f"  Make sure to run: python -m uvicorn app.main:app --host 0.0.0.0 --port 8000")
        exit(1)
    
    print("✓ Server is available")
    
    # Тесты
    test_segment()
    test_try_on()
    
    print("\n" + "=" * 40)
    print("All tests completed!")
