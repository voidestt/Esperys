using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TeleportTrigger : MonoBehaviour
{

    public Transform teleportTarget;

    public string playerTag = "Player";

    public bool teleportOnce = false;

    private bool hasTeleported = false;

    private void OnTriggerEnter(Collider other)
    {
        
        if (!other.CompareTag(playerTag)) return;

       
        if (teleportOnce && hasTeleported) return;

        if (teleportTarget == null)
        {
            Debug.LogError("TeleportTrigger: Не назначена точка телепортации (Teleport Target)!");
            return;
        }

        TeleportPlayer(other.gameObject);
        hasTeleported = true;
    }

    private void TeleportPlayer(GameObject player)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
            player.transform.position = teleportTarget.position;
            cc.enabled = true;
        }
        else
        {
            player.transform.position = teleportTarget.position;
        }

        player.transform.rotation = teleportTarget.rotation;

        Debug.Log("Игрок телепортирован!");
    }
}