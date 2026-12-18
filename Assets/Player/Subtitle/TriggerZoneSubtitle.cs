using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SubtitleTrigger : MonoBehaviour
{
    public string subtitleText = "Как красиво на улице";
    public float duration = 4f;
    public string playerTag = "Player";

    public bool showOnce = false;
    private bool hasShown = false;

    private void OnTriggerEnter(Collider other)
    {
        
        if (!other.CompareTag(playerTag)) return;

        
        if (showOnce && hasShown) return;

       
        if (SubtitleManager.Instance == null)
        {
            Debug.LogWarning("SubtitleTrigger: SubtitleManager.Instance не найден!");
            return;
        }

        SubtitleManager.Instance.ShowSubtitle(subtitleText, duration);
        hasShown = true;
    }
}