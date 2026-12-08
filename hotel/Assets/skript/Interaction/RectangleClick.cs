using UnityEngine;

// ⑥ 직접 영역 판정 방식 (Collider2D·EventSystem 사용 안 함)
[RequireComponent(typeof(ClickableObject))]
public class RectangleClick : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Rect clickArea = new Rect(-0.5f, -0.5f, 1f, 1f);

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
        Plane plane = new Plane(transform.forward, transform.position);

        if (!plane.Raycast(ray, out float distance))
            return;

        Vector3 worldPosition = ray.GetPoint(distance);
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
        Vector2 point = new Vector2(localPosition.x, localPosition.y);

        if (clickArea.Contains(point))
        {
            GetComponent<ClickableObject>().Interact();
        }
    }
}
