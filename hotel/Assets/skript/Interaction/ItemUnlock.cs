using UnityEngine;

public class ItemUnlock : MonoBehaviour
{
    [SerializeField] private string itemId = "recipe_001";

    private bool unlocked;

    public void Unlock()
    {
        if (unlocked)
            return;

        unlocked = true;
        GameMessage.Show($"아이템 해금: {itemId}"); // Console에도 출력됨
    }
}
