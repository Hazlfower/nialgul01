using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class DayManager : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject dayEndPanel;
    public TMP_Text dayText;
    public TMP_Text dayEndText;
    public Image loadingImage;
    public RectTransform slider;      // 패널 2개를 담은 부모 (이걸 통째로 옆으로 민다)

    public float slideTime = 1f;      // 옆으로 미는 데 걸리는 시간(초)
    public int day = 1;
    public int week = 1;
    public bool dayDone = false;

    float screenWidth;                // 화면 한 칸의 너비
    bool isMoving = false;            // 지금 미는 중인지

    void Start()
    {
        // 화면 너비를 구해서 패널을 [심사 화면][하루 끝 화면] 순서로 옆에 나란히 놓기
        screenWidth = slider.rect.width;
        mainPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        dayEndPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(screenWidth, 0);

        slider.anchoredPosition = Vector2.zero;   // 처음엔 심사 화면이 보이게

        mainPanel.SetActive(true);
        dayEndPanel.SetActive(true);              // 옆에 대기시켜야 하니까 꺼두지 않음
        UpdateDayText();
    }

    // 하루 끝 화면에 죄수 그림 띄우기 (Resources/images/번호.png)
    void LoadImg(int id)
    {
        Sprite sprite_load = Resources.Load<Sprite>("images/" + id);

        if (sprite_load == null)   // 그 번호 그림이 없으면 숨김
        {
            loadingImage.enabled = false;
            return;
        }

        loadingImage.sprite = sprite_load;
        loadingImage.enabled = true;
    }

    void UpdateDayText()
    {
        dayText.text = $"{week}주차 {day}일째";
    }

    // 영입/거절이 끝나면 PrisonerGenerator가 이 함수를 부름
    public void EndDay(int prisonerId)
    {
        dayDone = true;
        StartCoroutine(EndDayRoutine(prisonerId));
    }

    IEnumerator EndDayRoutine(int prisonerId)
    {
        yield return new WaitForSeconds(1.5f);   // 결과 글자를 읽을 시간 주기

        if (day == 7)
            dayEndText.text = $"{week}주차 종료!\n일주일 동안 수고했습니다.";
        else
            dayEndText.text = $"{week}주차 {day}일째 종료";

        LoadImg(prisonerId);

        // 판 전체를 왼쪽으로 화면 1칸만큼 밀기 → 하루 끝 화면 도착
        yield return StartCoroutine(SlideTo(-screenWidth));
    }

    // "다음 날" 버튼
    public void NextDay()
    {
        if (isMoving) return;   // 미는 중에 또 누르면 무시

        day++;
        if (day > 7)        // 일주일이 지나면
        {
            day = 1;
            week++;
            // 나중에 주간 이벤트(팀 배정 등)를 여기에 넣으면 돼요
        }

        dayDone = false;
        UpdateDayText();

        // 판 전체를 원래 자리로 되돌리기 → 심사 화면 도착
        StartCoroutine(SlideTo(0));
    }

    // 판(slider)을 x 위치까지 부드럽게 밀기
    IEnumerator SlideTo(float targetX)
    {
        isMoving = true;

        Vector2 startPos = slider.anchoredPosition;
        Vector2 endPos = new Vector2(targetX, 0);
        float t = 0;
        while (t < slideTime)
        {
            t += Time.deltaTime;
            float rate = Mathf.SmoothStep(0, 1, t / slideTime);   // 처음과 끝은 천천히, 가운데는 빠르게
            slider.anchoredPosition = Vector2.Lerp(startPos, endPos, rate);
            yield return null;
        }
        slider.anchoredPosition = endPos;

        isMoving = false;
    }
}
