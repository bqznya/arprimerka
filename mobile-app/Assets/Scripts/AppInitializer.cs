using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// Главный инициализатор приложения.
/// Проверяет подключение к серверу и запускает AR сессию.
/// </summary>
public class AppInitializer : MonoBehaviour
{
    [Header("Settings")]
    public string serverUrl = "http://localhost:8000";
    public float connectionTimeout = 5.0f;
    
    [Header("UI")]
    public GameObject loadingPanel;
    public GameObject arPanel;
    public UnityEngine.UI.Text statusText;
    
    private void Start()
    {
        StartCoroutine(InitializeApp());
    }
    
    private IEnumerator InitializeApp()
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(true);
        
        if (arPanel != null)
            arPanel.SetActive(false);
        
        // Проверка подключения к серверу
        float startTime = Time.time;
        bool isConnected = false;
        
        while (Time.time - startTime < connectionTimeout && !isConnected)
        {
            if (statusText != null)
                statusText.text = "Connecting to server...";
            
            ApiManager.Instance.baseUrl = serverUrl;
            
            yield return ApiManager.Instance.HealthCheck(connected => isConnected = connected);
            
            if (!isConnected)
                yield return new WaitForSeconds(1.0f);
        }
        
        if (isConnected)
        {
            if (statusText != null)
                statusText.text = "Connected! Starting AR...";
            
            yield return new WaitForSeconds(0.5f);
            
            // Запуск AR
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            
            if (arPanel != null)
                arPanel.SetActive(true);
        }
        else
        {
            if (statusText != null)
                statusText.text = "Server not available. Check connection.";
        }
    }
}
