using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// Контроллер AR камеры.
/// Захватывает кадры и отправляет на сервер для обработки.
/// </summary>
[RequireComponent(typeof(Camera))]
public class ARCameraController : MonoBehaviour
{
    public static ARCameraController Instance { get; private set; }
    
    [Header("Camera Settings")]
    [Range(1, 10)]
    public float captureInterval = 0.5f; // Интервал захвата кадров (сек)
    public int targetWidth = 640;
    public int targetHeight = 480;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    private Camera arCamera;
    private Texture2D capturedTexture;
    private RenderTexture renderTexture;
    private float lastCaptureTime;
    private bool isProcessing;
    
    public event Action<Texture2D> OnFrameCaptured;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        arCamera = GetComponent<Camera>();
        
        // Создаем RenderTexture для захвата кадров
        renderTexture = new RenderTexture(targetWidth, targetHeight, 24);
        capturedTexture = new Texture2D(targetWidth, targetHeight, TextureFormat.RGB24, false);
        
        arCamera.targetTexture = renderTexture;
    }
    
    private void Update()
    {
        // Захват кадра по таймеру
        if (Time.time - lastCaptureTime >= captureInterval && !isProcessing)
        {
            StartCoroutine(CaptureFrame());
            lastCaptureTime = Time.time;
        }
    }
    
    /// <summary>
    /// Захватить текущий кадр с камеры.
    /// </summary>
    private IEnumerator CaptureFrame()
    {
        isProcessing = true;
        
        yield return new WaitForEndOfFrame();
        
        // Читаем пиксели из RenderTexture
        RenderTexture.active = renderTexture;
        capturedTexture.ReadPixels(new Rect(0, 0, targetWidth, targetHeight), 0, 0);
        capturedTexture.Apply();
        RenderTexture.active = null;
        
        // Создаем копию для отправки (оригинал может измениться)
        Texture2D textureCopy = new Texture2D(capturedTexture.width, capturedTexture.height, TextureFormat.RGB24, false);
        textureCopy.SetPixels(capturedTexture.GetPixels());
        textureCopy.Apply();
        
        OnFrameCaptured?.Invoke(textureCopy);
        
        isProcessing = false;
    }
    
    /// <summary>
    /// Получить текущий кадр камеры.
    /// </summary>
    public Texture2D GetCurrentFrame()
    {
        RenderTexture.active = renderTexture;
        capturedTexture.ReadPixels(new Rect(0, 0, targetWidth, targetHeight), 0, 0);
        capturedTexture.Apply();
        RenderTexture.active = null;

        return capturedTexture;
    }

    /// <summary>
    /// Вызвать событие захвата кадра извне (для WebCamTexture).
    /// </summary>
    public void InvokeOnFrameCaptured(Texture2D frame)
    {
        OnFrameCaptured?.Invoke(frame);
    }

    private void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label($"FPS: {1.0f / Time.deltaTime:F1}");
        GUILayout.Label($"Resolution: {targetWidth}x{targetHeight}");
        GUILayout.Label($"Processing: {isProcessing}");
        GUILayout.EndArea();
    }
    
    private void OnDestroy()
    {
        if (renderTexture != null)
            Destroy(renderTexture);
        if (capturedTexture != null)
            Destroy(capturedTexture);
    }
}
