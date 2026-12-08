using UnityEngine;
using UnityEngine.SceneManagement;


public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredItemId = "key_001";
    [SerializeField] private bool consumeItem = true;

    [SerializeField, TextArea] private string lockedMessage = "잠겨이ㅅ는 문";
    [SerializeField, TextArea] private string openMessage = "알로호모라";
    [SerializeField, TextArea] private string alreadyOpenMessage = "열린문";

    [SerializeField] private string nextSceneName = "";

    [SerializeField] private Color openColor = new Color(0.15f, 0.1f, 0.05f, 1f);

    private bool opened;

    public void Open()
    {
        if (opened)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
            else
                GameMessage.Show(alreadyOpenMessage);
            return;
        }

        if (!Inventory.Has(requiredItemId))
        {
            GameMessage.Show(lockedMessage);
            return;
        }

        if (consumeItem)
            Inventory.Remove(requiredItemId);

        opened = true;
        GameMessage.Show(openMessage);

        if (TryGetComponent<SpriteRenderer>(out var sr))
            sr.color = openColor;
    }
}
