using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Отображает веб-камеру на фоне сцены.
/// Вешается на Canvas вместе с RawImage.
/// </summary>
[RequireComponent(typeof(RawImage))]
public class WebCamBackground : MonoBehaviour
{
    [Header("Settings")]
    public WebCamCapture webCamSource;
    
    private RawImage rawImage;
    private RectTransform rectTransform;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();
        
        // Растянуть на весь экран
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private void Start()
    {
        if (webCamSource == null)
        {
            webCamSource = FindObjectOfType<WebCamCapture>();
        }
    }

    private void Update()
    {
        if (webCamSource != null && webCamSource.WebCamTexture != null && webCamSource.WebCamTexture.isPlaying)
        {
            rawImage.texture = webCamSource.WebCamTexture;
            
                    // Отразить по горизонтали (зеркально)
            rawImage.uvRect = new Rect(1, 0, -1, 1);
        }
    }
}
