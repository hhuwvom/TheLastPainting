using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 共用文字面板。掛在保持啟用的 Canvas 上，Overlay 負責全畫面 UI 遮擋。
/// </summary>
[DisallowMultipleComponent]
public class DialoguePanelController : MonoBehaviour
{
    [SerializeField] private GameObject dialogueOverlay;
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        Hide();

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }
    }

    public void ShowText(string title, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            Debug.LogWarning("文字面板的內容不可為空。", this);
            return;
        }

        if (dialogueOverlay == null || titleText == null || contentText == null || closeButton == null)
        {
            Debug.LogError("請先綁定文字面板的 Overlay、Title Text、Content Text 與 Close Button。", this);
            return;
        }

        // 每次顯示都重新設定，避免上一次的標題或內容殘留。
        titleText.text = title ?? string.Empty;
        bool hasTitle = !string.IsNullOrWhiteSpace(title);
        titleText.gameObject.SetActive(hasTitle);
        if (titlePanel != null)
        {
            titlePanel.SetActive(hasTitle);
        }
        contentText.text = content;
        dialogueOverlay.SetActive(true);
    }

    public void Hide()
    {
        if (dialogueOverlay != null)
        {
            dialogueOverlay.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(Hide);
        }
    }
}
