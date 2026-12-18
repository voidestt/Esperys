using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class SubtitleManager : MonoBehaviour
{
    public static SubtitleManager Instance { get; private set; }

    public GameObject subtitlePanel;      
    public TextMeshProUGUI subtitleText;  

    public float fadeDuration = 0.2f;      
    
    private CanvasGroup canvasGroup;
    private Coroutine currentCoroutine;

    void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

       
        if (subtitlePanel != null)
        {
            canvasGroup = subtitlePanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = subtitlePanel.AddComponent<CanvasGroup>();

           
            subtitlePanel.SetActive(false);
            canvasGroup.alpha = 0f;
        }
        else
        {
            Debug.LogError("SubtitleManager: Не назначен subtitlePanel в инспекторе!");
        }
    }

    /// <summary>
    /// Показать субтитр на определенное время.
    /// </summary>
    public void ShowSubtitle(string text, float duration = 3f)
    {
        if (subtitlePanel == null || subtitleText == null)
        {
            Debug.LogWarning("SubtitleManager: Не назначены UI элементы!");
            return;
        }

        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(SubtitleRoutine(text, duration));
    }

    /// <summary>
    /// Скрыть субтитр принудительно.
    /// </summary>
    public void HideSubtitle()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator SubtitleRoutine(string text, float duration)
    {
        subtitleText.text = text;
        subtitlePanel.SetActive(true);
        
        yield return StartCoroutine(FadeInRoutine());

        if (duration > 0)
        {
            yield return new WaitForSeconds(duration);
            yield return StartCoroutine(FadeOutRoutine());
        }
    }

    private IEnumerator FadeInRoutine()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOutRoutine()
    {
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        subtitlePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            SubtitleManager.Instance.ShowSubtitle("Привет, я — Коннор.", 3f);
        }
    }
}