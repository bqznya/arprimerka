using UnityEngine;
using System.Collections;
using System;

/// <summary>
/// Менеджер наложения вышивки.
/// Получает маску с сервера и накладывает вышивку на камеру.
/// </summary>
public class EmbroideryOverlay : MonoBehaviour
{
    [Header("Embroidery Settings")]
    public Texture2D embroideryTexture; // Текстура вышивки (PNG с прозрачностью)
    public float embroideryScale = 1.0f;
    public Vector2 embroideryOffset = Vector2.zero;
    
    [Header("References")]
    public ARCameraController cameraController;
    public ApiManager apiManager;
    
    private Texture2D currentMask;
    private float[] currentBbox;
    private bool hasSegmentation;
    private Material overlayMaterial;

    /// <summary>
    /// Получить текущий bbox (для отладки).
    /// </summary>
    public float[] GetBbox() => currentBbox;
    
    /// <summary>
    /// Есть ли активная сегментация.
    /// </summary>
    public bool HasSegmentation => hasSegmentation;
    
    private void Start()
    {
        // Подписка на события
        if (cameraController != null)
            cameraController.OnFrameCaptured += OnFrameCaptured;
        
        if (apiManager != null)
        {
            apiManager.OnSegmentationReceived += OnSegmentationReceived;
            apiManager.OnError += OnError;
        }
        
        // Создание материала для наложения
        overlayMaterial = new Material(Shader.Find("UI/Default"));
    }
    
    /// <summary>
    /// Обработка захваченного кадра.
    /// </summary>
    private void OnFrameCaptured(Texture2D frame)
    {
        // Отправляем каждый кадр на сегментацию (для обновления bbox)
        if (apiManager != null && !isProcessing)
        {
            isProcessing = true;
            StartCoroutine(SegmentFrameWithCooldown(frame));
        }
    }
    
    private bool isProcessing = false;
    
    /// <summary>
    /// Отправить кадр с задержкой (чтобы не спамить).
    /// </summary>
    private System.Collections.IEnumerator SegmentFrameWithCooldown(Texture2D frame)
    {
        yield return apiManager.SegmentFrame(frame);
        yield return new WaitForSeconds(0.3f); // Задержка между запросами
        isProcessing = false;
    }
    
    /// <summary>
    /// Получение результата сегментации.
    /// </summary>
    private void OnSegmentationReceived(string maskBase64, float[] bbox)
    {
        // Декодирование маски из base64
        byte[] maskData = Convert.FromBase64String(maskBase64);
        currentMask = new Texture2D(2, 2);
        currentMask.LoadImage(maskData);

        currentBbox = bbox;
        hasSegmentation = true;

        Debug.Log($"[EmbroideryOverlay] Segmentation received!");
        Debug.Log($"  BBox: [{bbox[0]:F1}, {bbox[1]:F1}, {bbox[2]:F1}, {bbox[3]:F1}]");
        Debug.Log($"  Mask size: {currentMask.width}x{currentMask.height}");
        Debug.Log($"  Screen size: {Screen.width}x{Screen.height}");
        
        // Рассчитываем экранные координаты
        float screenX = bbox[0] * (Screen.width / 640f);
        float screenY = Screen.height - bbox[1] * (Screen.height / 480f);
        Debug.Log($"  Screen pos: ({screenX:F1}, {screenY:F1})");
    }
    
    private void OnError(string error)
    {
        Debug.LogError($"API Error: {error}");
        hasSegmentation = false; // Пробуем снова
    }
    
    private void OnGUI()
    {
        if (!hasSegmentation || currentMask == null)
        {
            GUILayout.BeginArea(new Rect(Screen.width - 200, 10, 190, 50));
            GUILayout.Label("Waiting for segmentation...");
            GUILayout.EndArea();
            return;
        }

        // Отображение вышивки поверх камеры
        if (embroideryTexture != null)
        {
            // Используем фиксированный размер (640x480) для консистентности с бэкендом
            float x = currentBbox[0] * (Screen.width / 640f);
            float y = Screen.height - currentBbox[1] * (Screen.height / 480f);
            float w = currentBbox[2] * (Screen.width / 640f);
            float h = currentBbox[3] * (Screen.height / 480f);

            // Применяем масштаб и смещение
            w *= embroideryScale;
            h *= embroideryScale;
            x += embroideryOffset.x;
            y += embroideryOffset.y;

            GUI.DrawTexture(new Rect(x - w/2, y - h/2, w, h), embroideryTexture);
        }
    }
    
    private void OnDestroy()
    {
        if (cameraController != null)
            cameraController.OnFrameCaptured -= OnFrameCaptured;
        
        if (apiManager != null)
        {
            apiManager.OnSegmentationReceived -= OnSegmentationReceived;
            apiManager.OnError -= OnError;
        }
        
        if (overlayMaterial != null)
            Destroy(overlayMaterial);
    }
}
