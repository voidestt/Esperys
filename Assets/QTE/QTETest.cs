using UnityEngine;
using UnityEngine.InputSystem;

public class QTETest : MonoBehaviour
{
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

       
        float w = Screen.width;
        float h = Screen.height;

        
        if (keyboard.zKey.wasPressedThisFrame)
        {
            CallQTE("Q", "Q (Центр)", new Vector2(w / 2, h / 2));
        }
       
        else if (keyboard.xKey.wasPressedThisFrame)
        {
            CallQTE("E", "E (Левый верх)", new Vector2(w * 0.25f, h * 0.75f));
        }
        
        else if (keyboard.cKey.wasPressedThisFrame)
        {
            CallQTE("F", "F (Правый верх)", new Vector2(w * 0.75f, h * 0.75f));
        }
       
        else if (keyboard.vKey.wasPressedThisFrame)
        {
            CallQTE("LSHIFT", "LShift (Левый низ)", new Vector2(w * 0.25f, h * 0.25f));
        }
       
        else if (keyboard.bKey.wasPressedThisFrame)
        {
            CallQTE("SPACE", "Space (Правый низ)", new Vector2(w * 0.75f, h * 0.25f));
        }
       
        else if (keyboard.nKey.wasPressedThisFrame)
        {
            Vector2 randomPos = new Vector2(Random.Range(w * 0.2f, w * 0.8f), Random.Range(h * 0.2f, h * 0.8f));
            CallQTE("Q", "Q (Случайно)", randomPos);
        }
    }

    private void CallQTE(string keyToPress, string debugName, Vector2 position)
    {
        Debug.Log($"<color=yellow>Тест: Вызов QTE '{debugName}' на позиции {position}</color>");

        QTEManager.Instance.StartQTE(
            keyToPress, 
            position, 
            3.0f, 
            () => Debug.Log($"<color=green>УСПЕХ! {keyToPress} нажата.</color>"), 
            () => Debug.Log($"<color=red>ПРОВАЛ! {keyToPress} не нажата.</color>")
        );
    }
}