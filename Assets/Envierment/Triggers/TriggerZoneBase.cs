using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerZoneBase : MonoBehaviour
{
    private ActionUI myUI;

    private void Awake()
    {
       
        myUI = GetComponentInChildren<ActionUI>(true);
        
        if (myUI == null)
            Debug.LogError($"[TriggerZoneBase] Не найден ActionUI в дочерних объектах {gameObject.name}!", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            if (myUI != null) myUI.ShowUI();
        }
    }

    private void OnTriggerExit(Collider other)
    {
       
        if (other.CompareTag("Player"))
        {
            if (myUI != null) myUI.HideUI();
        }
    }
}