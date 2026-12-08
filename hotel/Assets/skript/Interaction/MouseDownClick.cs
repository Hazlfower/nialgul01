using UnityEngine;

// ① OnMouseDown 방식 (기존 Input Manager 필요: Active Input Handling = Both)
[RequireComponent(typeof(ClickableObject))]
public class MouseDownClick : MonoBehaviour
{
    private void OnMouseDown()
    {
        GetComponent<ClickableObject>().Interact();
    }
}
