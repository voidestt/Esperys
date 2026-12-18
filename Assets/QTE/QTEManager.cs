using UnityEngine;
using System;

public class QTEManager : MonoBehaviour
{
    public static QTEManager Instance { get; private set; }

    
    public QTEUIController uiController;

    private void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
            Debug.Log("QTEManager: Инициализирован.");
        }
        else 
        {
            Debug.LogWarning("QTEManager: На сцене больше одного менеджера! Удаляю дубликат.");
            Destroy(gameObject);
        }
    }

    public void StartQTE(string keyName, Vector2 screenPosition, float timeLimit, Action onSuccess, Action onFail)
    {
        Debug.Log($"QTEManager: Получен вызов QTE на клавишу {keyName}. Позиция: {screenPosition}");
        
        if (uiController != null)
        {
            uiController.ShowQTE(keyName, screenPosition, timeLimit, onSuccess, onFail);
        }
        else
        {
            Debug.LogError("QTEManager: ОШИБКА! Поле UI Controller пустое. Перетащите Canvas в инспектор!");
        }
    }
}