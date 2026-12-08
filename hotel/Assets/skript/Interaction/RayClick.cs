using UnityEngine;

// ③ Physics2D.GetRayIntersection 방식 (ClickManager에 하나만 붙임)
public class RayClick : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private LayerMask clickableLayers = ~0;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
        {
            Debug.LogError("클릭 판정용 카메라가 없습니다.");
            enabled = false;
        }
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);

        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, clickableLayers);

        if (hit.collider != null &&
            hit.collider.TryGetComponent<ClickableObject>(out var target))
        {
            target.Interact();
        }
    }
}
