using UnityEngine;

/// <summary>
/// Отладочная визуализация bbox.
/// Вешается на любой объект в сцене.
/// Рисует прямоугольник вокруг области вышивки.
/// </summary>
public class BboxDebug : MonoBehaviour
{
    [Header("References")]
    public EmbroideryOverlay overlay;
    
    [Header("Debug")]
    public Color boxColor = Color.green;
    public bool showDebugInfo = true;

    private void Start()
    {
        if (overlay == null)
        {
            overlay = FindObjectOfType<EmbroideryOverlay>();
        }
    }

    private void OnGUI()
    {
        if (!showDebugInfo || overlay == null) return;
        
        float[] bbox = overlay.GetBbox();
        bool hasSeg = overlay.HasSegmentation;
        
        GUILayout.BeginArea(new Rect(Screen.width - 250, 10, 240, 150));
        GUILayout.Box("BBox Debug");
        
        if (hasSeg && bbox != null && bbox.Length == 4)
        {
            GUILayout.Label($"Has Segmentation: YES");
            GUILayout.Label($"BBox: [{bbox[0]:F0}, {bbox[1]:F0}, {bbox[2]:F0}, {bbox[3]:F0}]");
            GUILayout.Label($"  X: {bbox[0]:F0}");
            GUILayout.Label($"  Y: {bbox[1]:F0}");
            GUILayout.Label($"  Width: {bbox[2]:F0}");
            GUILayout.Label($"  Height: {bbox[3]:F0}");
            
            // Позиция на экране
            float screenX = bbox[0] * (Screen.width / 640f);
            float screenY = Screen.height - bbox[1] * (Screen.height / 480f);
            GUILayout.Label($"Screen Pos: ({screenX:F0}, {screenY:F0})");
        }
        else
        {
            GUILayout.Label($"Has Segmentation: NO");
            GUILayout.Label("Waiting for server...");
        }
        
        GUILayout.EndArea();
    }

    private void OnPostRender()
    {
        if (!showDebugInfo || overlay == null) return;
        
        float[] bbox = overlay.GetBbox();
        if (bbox == null || bbox.Length != 4) return;
        
        // Конвертируем в экранные координаты
        float x = bbox[0] * (Screen.width / 640f);
        float y = bbox[1] * (Screen.height / 480f);
        float w = bbox[2] * (Screen.width / 640f);
        float h = bbox[3] * (Screen.height / 480f);
        
        // Рисуем прямоугольник
        GL.PushMatrix();
        GL.LoadPixelMatrix();
        
        Material mat = new Material(Shader.Find("UI/Default"));
        mat.SetPass(0);
        
        GL.Begin(GL.LINES);
        GL.Color(boxColor);
        
        // Прямоугольник
        GL.Vertex3(x, Screen.height - y, 0);
        GL.Vertex3(x + w, Screen.height - y, 0);
        
        GL.Vertex3(x + w, Screen.height - y, 0);
        GL.Vertex3(x + w, Screen.height - (y + h), 0);
        
        GL.Vertex3(x + w, Screen.height - (y + h), 0);
        GL.Vertex3(x, Screen.height - (y + h), 0);
        
        GL.Vertex3(x, Screen.height - (y + h), 0);
        GL.Vertex3(x, Screen.height - y, 0);
        
        GL.End();
        GL.PopMatrix();
    }
}
