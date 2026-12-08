using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private string itemId = "key_001";

    private bool collected;

    public void Collect()
    {
        if (collected)
            return;

        collected = true;
        Inventory.Add(itemId); // 씬에 Inventory가 없으면 아무 일도 안 함
        GameMessage.Show($"아이템 획득: {itemId}");
        gameObject.SetActive(false);
    }
}
