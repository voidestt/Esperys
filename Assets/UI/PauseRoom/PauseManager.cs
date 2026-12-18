using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    
    public Camera playerCamera;
    public Camera pauseRoomCamera;
    public Animator pauseCameraAnimator;

    
    public GameObject pauseMenuUI;
    
    private bool isPaused = false;
    private bool isTransitioning = false;

    void Start()
    {
        playerCamera.enabled = true;
        pauseRoomCamera.enabled = false;
        pauseMenuUI.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isTransitioning) return; 

            if (isPaused) StartCoroutine(UnpauseRoutine());
            else StartCoroutine(PauseRoutine());
        }
    }

    private IEnumerator PauseRoutine()
    {
        isTransitioning = true;
        
        
        playerCamera.enabled = false;
        pauseRoomCamera.enabled = true;
        
        
        pauseCameraAnimator.SetTrigger("PlayZoomOut");
        
       
        float animLength = pauseCameraAnimator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSecondsRealtime(animLength);

        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isPaused = true;
        isTransitioning = false;
    }

    public void Unpause()
    {
        if (isPaused && !isTransitioning) StartCoroutine(UnpauseRoutine());
    }

    private IEnumerator UnpauseRoutine()
    {
        isTransitioning = true;
        
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; 

       
        pauseCameraAnimator.SetTrigger("PlayZoomIn");
        
        
        float animLength = pauseCameraAnimator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSecondsRealtime(animLength);

       
        pauseRoomCamera.enabled = false;
        playerCamera.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isPaused = false;
        isTransitioning = false;
    }
}