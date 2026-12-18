using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class CatSceneManager : MonoBehaviour
{
    
    public DetroitStyleController playerController;

   
    public Camera mainCamera;
    public Camera cutsceneCamera;

    
    public Animator cutsceneAnimator;

   
    
    public float defaultCutsceneDuration = 5f;

    private bool isCutscenePlaying = false;
    private Coroutine currentCutsceneCoroutine;

    /// <summary>
    /// Запуск катсцены по имени состояния в Animator.
    /// </summary>
    /// <param name="stateName">Имя состояния в Animator (например, "Scene5")</param>
    /// <param name="duration">Длительность катсцены (если <= 0 — используется значение по умолчанию)</param>
    public void PlayCutscene(string stateName, float duration = -1f)
    {
        if (isCutscenePlaying)
        {
            Debug.LogWarning("Катсцена уже идет!");
            return;
        }

        if (cutsceneAnimator == null)
        {
            Debug.LogError("Animator не назначен!");
            return;
        }

        if (duration <= 0)
            duration = defaultCutsceneDuration;

        currentCutsceneCoroutine = StartCoroutine(CutsceneRoutine(stateName, duration));
    }

    private IEnumerator CutsceneRoutine(string stateName, float duration)
    {
        isCutscenePlaying = true;

       
        if (playerController != null)
        {
            playerController.CanMove = false;
            playerController.CanLook = false;
        }

        
        SetCutsceneCameraActive(true);

        
        cutsceneAnimator.Play(stateName, 0, 0f);

        
        float timer = 0f;
        while (timer < duration && isCutscenePlaying)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        
        if (isCutscenePlaying)
        {
            FinishCutscene();
        }
    }

    /// <summary>
    /// Вызывается из Animation Event в конце катсцены (или из кода).
    /// </summary>
    public void OnCutsceneEnd()
    {
        if (!isCutscenePlaying) return;

        if (currentCutsceneCoroutine != null)
        {
            StopCoroutine(currentCutsceneCoroutine);
            currentCutsceneCoroutine = null;
        }

        FinishCutscene();
        Debug.Log("Катсцена завершена по событию.");
    }

    private void FinishCutscene()
    {
       
        SetCutsceneCameraActive(false);

       
        if (playerController != null)
        {
            playerController.CanMove = true;
            playerController.CanLook = true;
        }

        isCutscenePlaying = false;
    }

    private void SetCutsceneCameraActive(bool active)
    {
        if (mainCamera != null)
            mainCamera.gameObject.SetActive(!active);

        if (cutsceneCamera != null)
            cutsceneCamera.gameObject.SetActive(active);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        
        if (keyboard.digit5Key.wasPressedThisFrame)
        {
            Debug.Log("Тест: Нажата 5, запускаю Scene5");
            PlayCutscene("Scene5", 3f);
        }
        if (keyboard.digit6Key.wasPressedThisFrame)
        {
            Debug.Log("Тест: Нажата 6, запускаю Scene6");
            PlayCutscene("Scene6", 4f);
        }
        if (keyboard.digit7Key.wasPressedThisFrame)
        {
            Debug.Log("Тест: Нажата 7, запускаю Scene7");
            PlayCutscene("Scene7", 5f);
        }
        if (keyboard.digit8Key.wasPressedThisFrame)
        {
            Debug.Log("Тест: Нажата 8, запускаю Scene8");
            PlayCutscene("Scene8", 6f);
        }
        if (keyboard.digit9Key.wasPressedThisFrame)
        {
            Debug.Log("Тест: Нажата 9, запускаю Scene9");
            PlayCutscene("Scene9", 7f);
        }
    }
}