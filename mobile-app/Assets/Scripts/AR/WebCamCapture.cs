using UnityEngine;

/// <summary>
/// Захват веб-камеры для тестирования в Unity Editor.
/// Вешается на Main Camera вместе с ARCameraController.
/// </summary>
[RequireComponent(typeof(Camera))]
public class WebCamCapture : MonoBehaviour
{
    [Header("WebCam Settings")]
    public bool useWebCam = true;
    public int requestedWidth = 640;  // Стандартный размер для бэкенда
    public int requestedHeight = 480;

    [Header("Debug")]
    public bool showPreview = true;

    private WebCamTexture webCamTexture;
    private ARCameraController arController;

    /// <summary>
    /// Получить текущую WebCamTexture.
    /// </summary>
    public WebCamTexture WebCamTexture => webCamTexture;
    
    /// <summary>
    /// Получить текущий кадр в нужном разрешении (для отладки).
    /// </summary>
    public Texture2D GetCurrentFrame()
    {
        if (webCamTexture == null || !webCamTexture.isPlaying) return null;
        
        Texture2D frame = new Texture2D(webCamTexture.width, webCamTexture.height, TextureFormat.RGBA32, false);
        frame.SetPixels(webCamTexture.GetPixels());
        frame.Apply();
        return frame;
    }

    private void Start()
    {
        if (!useWebCam) return;

        arController = GetComponent<ARCameraController>();

        // Запуск веб-камеры
        StartCoroutine(StartWebCam());
    }

    private System.Collections.IEnumerator StartWebCam()
    {
        // Проверка разрешений
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);

        if (Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            // Получить список камер
            WebCamDevice[] devices = WebCamTexture.devices;
            Debug.Log($"[WebCamCapture] Найдено камер: {devices.Length}");
            for (int i = 0; i < devices.Length; i++)
            {
                Debug.Log($"  - {devices[i].name}");
            }

            // Выбрать первую доступную камеру
            string deviceName = devices.Length > 0 ? devices[0].name : null;

            if (deviceName != null)
            {
                webCamTexture = new WebCamTexture(deviceName, requestedWidth, requestedHeight, 30);
                webCamTexture.Play();
                Debug.Log($"[WebCamCapture] Запущена камера: {deviceName}");
            }
            else
            {
                Debug.LogError("[WebCamCapture] Веб-камеры не найдены!");
            }
        }
        else
        {
            Debug.LogError("[WebCamCapture] Нет доступа к веб-камере!");
        }
    }

    private void Update()
    {
        if (!useWebCam || webCamTexture == null || !webCamTexture.isPlaying) return;
        if (arController == null) return;

        // Проверка готовности кадра
        if (webCamTexture.didUpdateThisFrame && webCamTexture.width > 16)
        {
            // Создать Texture2D из веб-камеры
            Texture2D frame = new Texture2D(webCamTexture.width, webCamTexture.height, TextureFormat.RGBA32, false);
            frame.SetPixels(webCamTexture.GetPixels());
            frame.Apply();

            // Вызвать событие захвата в ARCameraController
            arController.InvokeOnFrameCaptured(frame);
        }
    }

    private void OnGUI()
    {
        if (!showPreview || webCamTexture == null || !webCamTexture.isPlaying) return;

        // Окно предпросмотра (левый нижний угол)
        GUILayout.BeginArea(new Rect(10, Screen.height - 140, 180, 130));
        GUILayout.Box("WebCam Preview");
        GUILayout.Label($"Size: {webCamTexture.width}x{webCamTexture.height}");
        GUILayout.Label($"FPS: {webCamTexture.requestedFPS:F1}");
        GUILayout.Label($"Playing: {webCamTexture.isPlaying}");
        
        // Рисуем кадр (отзеркаленный)
        GUI.DrawTexture(new Rect(10, Screen.height - 110, 120, 90), webCamTexture);
        GUILayout.EndArea();
    }

    private void OnApplicationQuit()
    {
        StopWebCam();
    }

    private void OnDestroy()
    {
        StopWebCam();
    }

    private void StopWebCam()
    {
        if (webCamTexture != null)
        {
            webCamTexture.Stop();
            Destroy(webCamTexture);
            Debug.Log("[WebCamCapture] Камера остановлена");
        }
    }
}
