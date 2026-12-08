using System;
using System.Collections.Generic;
using UnityEngine;

// 아이템 ID 목록만 기억 (화면 표시 없음)
// 가방 패널을 만들면 Inventory.Changed += 함수; 로 받아서 Inventory.Items를 그리면 됨
public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public static event Action Changed;

    private readonly List<string> items = new List<string>();

    public static IReadOnlyList<string> Items =>
        Instance != null ? Instance.items : (IReadOnlyList<string>)Array.Empty<string>();

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static bool Has(string itemId)
    {
        return Instance != null && Instance.items.Contains(itemId);
    }

    public static void Add(string itemId)
    {
        if (Instance == null || string.IsNullOrEmpty(itemId) || Instance.items.Contains(itemId))
            return;

        Instance.items.Add(itemId);
        Changed?.Invoke();
    }

    public static bool Remove(string itemId)
    {
        if (Instance == null || !Instance.items.Remove(itemId))
            return false;

        Changed?.Invoke();
        return true;
    }
}
