using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 포인트앤클릭 클릭 처리 (씬에 하나만)
// - 클릭한 위치의 ClickableObject를 찾아서 바로 Interact() 호출
// - 겹쳐 있으면 Sorting Order가 가장 높은(앞에 그려진) 대상을 고름
// - UI(패널, 버튼 등) 위를 클릭하면 뒤의 오브젝트는 반응하지 않음
public class ClickInteractor : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private LayerMask clickableLayers = ~0;

    [Tooltip("켜면 UI 위를 클릭했을 때 월드 오브젝트가 반응하지 않음 (대화 패널이 열려 있을 때 등)")]
    [SerializeField] private bool blockWhenOverUI = true;

    private readonly List<Collider2D> results = new List<Collider2D>();
    private ContactFilter2D filter;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
        {
            Debug.LogError("클릭 판정용 카메라가 없습니다.");
            enabled = false;
            return;
        }

        filter = new ContactFilter2D();
        filter.SetLayerMask(clickableLayers);
        filter.useTriggers = true;
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (blockWhenOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        ClickableObject target = FindClickable(MouseWorldPosition());
        if (target != null)
            target.Interact();
    }

    private Vector2 MouseWorldPosition()
    {
        Vector3 screen = Input.mousePosition;
        screen.z = -targetCamera.transform.position.z;
        return targetCamera.ScreenToWorldPoint(screen);
    }

    private ClickableObject FindClickable(Vector2 worldPoint)
    {
        results.Clear();
        Physics2D.OverlapPoint(worldPoint, filter, results);

        ClickableObject best = null;
        int bestOrder = int.MinValue;

        foreach (Collider2D hit in results)
        {
            if (!hit.TryGetComponent<ClickableObject>(out var clickable))
                continue;

            int order = hit.TryGetComponent<SpriteRenderer>(out var sr) ? sr.sortingOrder : 0;
            if (order > bestOrder)
            {
                best = clickable;
                bestOrder = order;
            }
        }

        return best;
    }
}
