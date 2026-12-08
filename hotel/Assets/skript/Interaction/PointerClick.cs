using UnityEngine;
using UnityEngine.EventSystems;

// ④ IPointerClickHandler 방식 (EventSystem + Main Camera의 Physics 2D Raycaster 필요)
[RequireComponent(typeof(ClickableObject))]
public class PointerClick : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        GetComponent<ClickableObject>().Interact();
    }
}
