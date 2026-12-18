using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuManager : MonoBehaviour
{
    [Header("Камеры")]
    public Camera mainCamera;      
    public Camera menuCamera;     

    [Header("Игрок")]
    public DetroitStyleController playerController;

    [Header("UI")]
    public GameObject mainMenuUI;  

    void Start()
    {
        Debug.Log("MainMenuManager: Start вызван!");

       
        if (menuCamera != null) menuCamera.gameObject.SetActive(true);
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);

       
        if (playerController != null)
        {
            playerController.CanMove = false;
            playerController.CanLook = false;
        }

       
        if (mainMenuUI != null)
        {
            Debug.Log("MainMenuManager: Включаю UI: " + mainMenuUI.name);
            mainMenuUI.SetActive(true);
        }
        else
        {
            Debug.LogError("MainMenuManager: mainMenuUI = NULL! Перетащите Canvas в инспектор!");
        }

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Вызывается по клику на кнопку "Играть".
    /// </summary>
    public void StartGame()
    {
        Debug.Log("MainMenuManager: StartGame вызван!");

        
        if (mainMenuUI != null) mainMenuUI.SetActive(false);

        
        if (menuCamera != null) menuCamera.gameObject.SetActive(false);
        if (mainCamera != null) mainCamera.gameObject.SetActive(true);

        
        if (playerController != null)
        {
            playerController.CanMove = true;
            playerController.CanLook = true;
        }

        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void QuitGame()
{
    Debug.Log("Выход из игры...");

    
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    
    Application.Quit();
#endif
}
}