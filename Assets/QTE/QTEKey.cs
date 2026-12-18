using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.InputSystem;

public class QTEKey : MonoBehaviour
{
    [Header("Настройки")]
    private Action onSuccess;
    private Action onFail;
    private float timeLimit;
    private Coroutine timerCoroutine;
    private bool isActive = false;
    private Key targetKey;

    void Awake()
    {
        
        gameObject.SetActive(false); 
    }

    public void StartQTE(string keyName, float time, Action successCallback, Action failCallback)
    {
        Debug.Log($"<color=green>[{gameObject.name}] ВКЛЮЧАЮ ОБЪЕКТ!</color>");
        
        
        gameObject.SetActive(true);

        isActive = true;
        timeLimit = time;
        onSuccess = successCallback;
        onFail = failCallback;

        switch (keyName.ToUpper())
        {
            case "Q": targetKey = Key.Q; break;
            case "E": targetKey = Key.E; break;
            case "F": targetKey = Key.F; break;
            case "LSHIFT": targetKey = Key.LeftShift; break;
            case "SPACE": targetKey = Key.Space; break;
        }

        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(TimerRoutine());
    }

    void Update()
    {
        if (!isActive) return;
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[targetKey].wasPressedThisFrame) Success();
    }

    private IEnumerator TimerRoutine()
    {
        float timer = timeLimit;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        if (isActive) Fail();
    }

    private void Success()
    {
        if (!isActive) return;
        isActive = false;
        StopAllCoroutines();
        Hide();
        onSuccess?.Invoke();
    }

    private void Fail()
    {
        if (!isActive) return;
        isActive = false;
        StopAllCoroutines();
        Hide();
        onFail?.Invoke();
    }

    private void Hide()
    {
        Debug.Log($"<color=red>[{gameObject.name}] ВЫКЛЮЧАЮ ОБЪЕКТ.</color>");
        gameObject.SetActive(false);
    }
}