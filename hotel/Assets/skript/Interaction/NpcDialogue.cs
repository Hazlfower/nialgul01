using UnityEngine;

public class NpcDialogue : MonoBehaviour
{
    [SerializeField] private string npcName = "마을 주민";

    [SerializeField, TextArea]
    private string dialogue = "안녕! 열쇠를 찾고 있니?";

    [Header("특정 아이템을 가졌을 때 (선택)")]
    [SerializeField] private string requiredItemId = "";

    [SerializeField, TextArea]
    private string dialogueWithItem = "";

    public void Talk()
    {
        bool hasItem = !string.IsNullOrEmpty(requiredItemId) && Inventory.Has(requiredItemId);
        string line = hasItem && !string.IsNullOrEmpty(dialogueWithItem) ? dialogueWithItem : dialogue;
        GameMessage.Show($"{npcName}: {line}");
    }
}
