using System;
using UnityEngine;

// 대사/안내 문장 전달 창구 (화면 표시 없음)
// 내 패널 스크립트에서 GameMessage.Shown += 함수; 로 받아서 텍스트를 띄우면 됨
public static class GameMessage
{
    public static event Action<string> Shown;

    public static void Show(string text)
    {
        Debug.Log(text);
        Shown?.Invoke(text);
    }
}
