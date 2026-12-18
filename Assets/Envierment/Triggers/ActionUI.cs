using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class ActionUI : MonoBehaviour
{
    
    public GameObject panel; 
    
    
    public float fadeDuration = 0.2f; 

   
    public RectTransform row1; 
    public RectTransform row2;
    public RectTransform row3;

    [Header("Настройки выбора")]
    public float scaleMultiplier = 1.2f; 
    public float scaleDuration = 0.1f;   
    public float waitBeforeHide = 0.4f;  

   
    private Vector3 originalScale1;
    private Vector3 originalScale2;
    private Vector3 originalScale3;

    private bool isUIActive = false;
    private bool isSelecting = false; 
    private Camera mainCamera;
    
    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    void Start()
    {
        mainCamera = Camera.main;
        
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        
        if (row1 != null) originalScale1 = row1.localScale;
        if (row2 != null) originalScale2 = row2.localScale;
        if (row3 != null) originalScale3 = row3.localScale;

        panel.SetActive(false);
        canvasGroup.alpha = 0f;
    }

    public void ShowUI()
    {
        isUIActive = true;
        isSelecting = false;
        panel.SetActive(true); 
        
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeIn());
    }

    public void HideUI()
    {
        isUIActive = false; 
        
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOut());
    }

    void Update()
    {
        if (!isUIActive || isSelecting) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return; 

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame) 
        {
           
            StartCoroutine(SelectActionRoutine(row1, originalScale1, DoAction1)); 
        }
        else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.qKey.wasPressedThisFrame)
        {
            StartCoroutine(SelectActionRoutine(row2, originalScale2, DoAction2));
        }
        else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.rKey.wasPressedThisFrame)
        {
            StartCoroutine(SelectActionRoutine(row3, originalScale3, DoAction3));
        }
    }

   
    private IEnumerator SelectActionRoutine(RectTransform targetRow, Vector3 baseScale, System.Action actionToExecute)
    {
        isSelecting = true; 
        isUIActive = false; 

        if (targetRow != null)
        {
           
            Vector3 targetScale = baseScale * scaleMultiplier;
            float elapsed = 0f;

           
            while (elapsed < scaleDuration)
            {
                elapsed += Time.deltaTime;
                targetRow.localScale = Vector3.Lerp(baseScale, targetScale, elapsed / scaleDuration);
                yield return null;
            }
            targetRow.localScale = targetScale;
        }

       
        actionToExecute?.Invoke();

       
        yield return new WaitForSeconds(waitBeforeHide);

       
        if (targetRow != null)
        {
            targetRow.localScale = baseScale; 
        }

       
        HideUI();
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        canvasGroup.alpha = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        float elapsedTime = 0f;
        float startAlpha = canvasGroup.alpha;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsedTime / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        panel.SetActive(false); 
    }

    private void DoAction1() => Debug.Log("Действие 1 выполнено!");
    private void DoAction2() => Debug.Log("Действие 2 выполнено!");
    private void DoAction3() => Debug.Log("Действие 3 выполнено!");
}