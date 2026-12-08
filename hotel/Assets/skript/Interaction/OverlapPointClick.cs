using UnityEngine;

// ② Physics2D.OverlapPoint 방식 (ClickManager에 하나만 붙임)
public class OverlapPointClick : MonoBehaviour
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

        // 카메라 회전 (0, 0, 0), 대상 평면 Z=0 기준
        Vector3 screenPosition = Input.mousePosition;
        screenPosition.z = -targetCamera.transform.position.z;

        Vector2 worldPosition = targetCamera.ScreenToWorldPoint(screenPosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition, clickableLayers);

        if (hit != null && hit.TryGetComponent<ClickableObject>(out var target))
        {
            target.Interact();
        }
    }
}
