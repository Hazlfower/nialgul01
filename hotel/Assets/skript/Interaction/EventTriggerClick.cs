using UnityEngine;
using UnityEngine.EventSystems;

// ⑦ Event Trigger → Pointer Click 방식 (EventSystem + Physics 2D Raycaster 필요)
[RequireComponent(typeof(ClickableObject))]
public class EventTriggerClick : MonoBehaviour
{
    public void HandlePointerClick(BaseEventData eventData)
    {
        if (!(eventData is PointerEventData pointerData))
            return;

        if (pointerData.button != PointerEventData.InputButton.Left)
            return;

        GetComponent<ClickableObject>().Interact();
    }
}
