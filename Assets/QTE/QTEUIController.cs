using UnityEngine;
using System;

public class QTEUIController : MonoBehaviour
{
    public void ShowQTE(string keyName, Vector2 screenPosition, float timeLimit, Action onSuccess, Action onFail)
    {
        string targetObjectName = "";
        
       
        switch (keyName.ToUpper())
        {
            case "Q": targetObjectName = "Key Q"; break;
            case "E": targetObjectName = "Key E"; break;
            case "F": targetObjectName = "Key F"; break;
            case "LSHIFT": targetObjectName = "Key Shift"; break;
            case "SPACE": targetObjectName = "Key Space"; break;
        }

       
        Transform child = transform.Find(targetObjectName);
        
        if (child != null)
        {
            QTEKey targetKey = child.GetComponent<QTEKey>();
            if (targetKey != null)
            {
                Debug.Log($"[QTEUIController] Нашел {targetObjectName}. Передаю управление.");
                
              
                RectTransform rt = child.GetComponent<RectTransform>();
                if (rt != null) rt.position = screenPosition;
                
               
                targetKey.StartQTE(keyName, timeLimit, onSuccess, onFail);
            }
            else
            {
                Debug.LogError($"[QTEUIController] На объекте {targetObjectName} нет скрипта QTEKey!");
            }
        }
        else
        {
            Debug.LogError($"[QTEUIController] Не могу найти объект с именем '{targetObjectName}' в иерархии Canvas!");
        }
    }
}