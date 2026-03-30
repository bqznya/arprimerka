using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System;
using Newtonsoft.Json;

/// <summary>
/// Менеджер для работы с API бэкенда.
/// Отправляет кадры камеры на сервер для сегментации.
/// </summary>
public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance { get; private set; }

    [Header("API Settings")]
    public string baseUrl = "http://localhost:8000";

    public event Action<string, float[]> OnSegmentationReceived;
    public event Action<string> OnTryOnReceived;
    public event Action<string> OnError;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Отправить кадр на сегментацию.
    /// </summary>
    public IEnumerator SegmentFrame(Texture2D texture)
    {
        string url = $"{baseUrl}/api/segment";

        byte[] imageData = texture.EncodeToPNG();
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", imageData, "image.png", "image/png");

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var response = JsonConvert.DeserializeObject<SegmentationResponse>(request.downloadHandler.text);
                OnSegmentationReceived?.Invoke(response.mask, response.bbox);
            }
            else
            {
                OnError?.Invoke($"Segmentation error: {request.error}");
            }
        }
    }

    /// <summary>
    /// Отправить кадр и вышивку для наложения.
    /// </summary>
    public IEnumerator TryOn(Texture2D cameraTexture, Texture2D embroideryTexture)
    {
        string url = $"{baseUrl}/api/try-on";

        byte[] cameraData = cameraTexture.EncodeToPNG();
        byte[] embroideryData = embroideryTexture.EncodeToPNG();

        WWWForm form = new WWWForm();
        form.AddBinaryData("file", cameraData, "camera.png", "image/png");
        form.AddBinaryData("embroidery", embroideryData, "embroidery.png", "image/png");

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var response = JsonConvert.DeserializeObject<TryOnResponse>(request.downloadHandler.text);
                OnTryOnReceived?.Invoke(response.result);
            }
            else
            {
                OnError?.Invoke($"Try-on error: {request.error}");
            }
        }
    }

    /// <summary>
    /// Проверка доступности сервера.
    /// </summary>
    public IEnumerator HealthCheck(Action<bool> callback)
    {
        string url = $"{baseUrl}/health";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            callback?.Invoke(request.result == UnityWebRequest.Result.Success);
        }
    }

    [Serializable]
    private class SegmentationResponse
    {
        public string mask;
        public float[] bbox;
    }

    [Serializable]
    private class TryOnResponse
    {
        public string result;
    }
}
