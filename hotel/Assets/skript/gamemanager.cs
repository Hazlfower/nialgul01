using UnityEngine;
using UnityEngine.InputSystem;

// 2D 프로젝트용 마우스 호버 하이라이트
public class gamemanager : MonoBehaviour
{
    [Header("감지 설정")]
    [SerializeField] private LayerMask targetLayer;

    [Header("밝게 하이라이트")]
    [SerializeField] private Color highlightColor = new Color(0.3f, 0.3f, 0.3f); // 원래 색에 더해지는 밝기

    private SpriteRenderer currentRenderer;
    private Color originalColor;
    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        HandleMouseHover();
    }

    public void HandleMouseHover()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || Mouse.current == null) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));

        Collider2D hit = Physics2D.OverlapPoint(worldPos, targetLayer);
        SpriteRenderer hitRenderer = hit != null ? hit.GetComponentInParent<SpriteRenderer>() : null;

        if (hitRenderer == currentRenderer) return;

        ClearCurrentHighlight();

        if (hitRenderer != null)
        {
            currentRenderer = hitRenderer;
            originalColor = hitRenderer.color;
            Color c = originalColor + highlightColor;
            c.a = originalColor.a;
            hitRenderer.color = c;
        }
    }

    private void ClearCurrentHighlight()
    {
        if (currentRenderer != null)
        {
            currentRenderer.color = originalColor;
            currentRenderer = null;
        }
    }

    void OnDisable()
    {
        ClearCurrentHighlight();
    }
}
