using UnityEngine;

/// <summary>
/// 保存物件的調查文字，供 ClickableObject 的無參數 UnityEvent 呼叫。
/// </summary>
[DisallowMultipleComponent]
public class DialogueTextTrigger : MonoBehaviour
{
    [SerializeField] private string title;
    [SerializeField, TextArea(3, 8)] private string content;

    public void Show()
    {
        // 每次使用時取得存活的共用 UI，不保存場景副本的參照。
        GameUI gameUI = GameUI.Instance;
        DialoguePanelController dialoguePanel = gameUI != null ? gameUI.DialoguePanelController : null;
        if (dialoguePanel == null)
        {
            Debug.LogError("找不到共用文字面板，請確認 GameUI 及其子階層的 DialoguePanelController。", this);
            return;
        }

        dialoguePanel.ShowText(title, content);
    }
}
