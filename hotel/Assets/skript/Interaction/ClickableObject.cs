using UnityEngine;
using UnityEngine.Events;

// 공통 상호작용: 클릭을 직접 감지하지 않고, 외부에서 Interact()를 호출하면 연결된 동작을 실행
public class ClickableObject : MonoBehaviour
{
    [Tooltip("마우스를 올렸을 때 보일 이름 (비우면 오브젝트 이름)")]
    [SerializeField] private string displayName = "";
    [SerializeField] private bool interactable = true;
    [SerializeField] private bool oneTimeOnly = false;

    [SerializeField]
    private UnityEvent onInteract = new UnityEvent();

    private bool used;

    // 에디터 도구(실습 메뉴)에서 이벤트를 자동 연결할 때 사용
    public UnityEvent OnInteract => onInteract;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? gameObject.name : displayName;

    public void Interact()
    {
        if (!interactable)
            return;

        if (oneTimeOnly && used)
            return;

        used = true;
        onInteract.Invoke();
    }

    public void SetInteractable(bool value)
    {
        interactable = value;
    }
}
