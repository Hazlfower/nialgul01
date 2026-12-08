using TMPro;
using UnityEngine;

// GameMessage.Show()로 보낸 문장을 패널 + TMP 텍스트로 화면에 표시
// ※ 항상 켜져 있는 오브젝트(Canvas 등)에 붙이기. 패널 자신에 붙이면 패널이 꺼졌을 때 메시지를 못 받음
public class DialoguePanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;   // 메시지가 뜰 때 켜질 패널
    [SerializeField] private TMP_Text text;      // 문장을 넣을 텍스트

    [Tooltip("몇 초 뒤 자동으로 닫을지 (0이면 클릭할 때까지 유지)")]
    [SerializeField] private float autoHideSeconds = 0f;

    [Tooltip("패널이 떠 있을 때 아무 곳이나 클릭하면 닫기")]
    [SerializeField] private bool closeOnClick = true;

    private float hideTime;
    private int shownFrame = -1;

    private void Awake()
    {
        Hide();
    }

    private void OnEnable()
    {
        GameMessage.Shown += Show;
    }

    private void OnDisable()
    {
        GameMessage.Shown -= Show;
    }

    private void Update()
    {
        if (!IsOpen)
            return;

        if (autoHideSeconds > 0f && Time.time >= hideTime)
        {
            Hide();
            return;
        }

        // 메시지를 띄운 바로 그 클릭으로 닫히지 않도록 같은 프레임은 무시
        if (closeOnClick && Input.GetMouseButtonDown(0) && Time.frameCount != shownFrame)
            Hide();
    }

    public bool IsOpen =>
        (panel != null && panel.activeSelf) || (text != null && text.gameObject.activeSelf);

    public void Show(string message)
    {
        if (panel != null)
            panel.SetActive(true);

        if (text != null)
        {
            text.gameObject.SetActive(true);
            text.text = message;
        }

        shownFrame = Time.frameCount;
        hideTime = Time.time + autoHideSeconds;
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);

        // 텍스트가 패널 밖(형제)에 있으면 같이 숨김
        if (text != null && (panel == null || !text.transform.IsChildOf(panel.transform)))
            text.gameObject.SetActive(false);
    }
}
