using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 管理門的解鎖狀態、外觀與簡短提示，不處理卡牌消耗或場景切換。
/// </summary>
[DisallowMultipleComponent]
public class DoorController : MonoBehaviour, IClickableEventHandler
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;
    [SerializeField] private Sprite openedSprite;
    [SerializeField] private UnityEvent onOpened = new UnityEvent();
    [SerializeField] private UnityEvent onEnter = new UnityEvent();

    // 各扇門可在 Inspector 設定自己的簡短提示。
    [SerializeField, TextArea] private string lockedMessage = "門鎖住了";
    [SerializeField, TextArea] private string unlockedMessage = "門解鎖了";
    [SerializeField, TextArea] private string openedMessage = "門打開了";

    public bool IsOpened { get; private set; }

    private bool isUnlocked;

    private void Awake()
    {
        UpdateSprite();
    }

    public void Unlock()
    {
        if (isUnlocked || IsOpened)
        {
            return;
        }

        // 只有首次解鎖才顯示提示。
        isUnlocked = true;
        UpdateSprite();
        ShowHint(unlockedMessage);
    }

    public void Open()
    {
        if (!isUnlocked || IsOpened)
        {
            return;
        }

        // 先完成狀態與外觀，事件重入時就不會再次開門。
        IsOpened = true;
        UpdateSprite();
        ShowHint(openedMessage);

        // 事件可能停用、銷毀物件；執行後不再存取門的狀態。
        onOpened.Invoke();
    }

    public void OnClick()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (IsOpened)
        {
            // 開門後的下一次點擊才進入；事件可能切場景，之後不再存取門。
            onEnter.Invoke();
            return;
        }

        if (isUnlocked)
        {
            Open();
            return;
        }

        ShowHint(lockedMessage);
    }

    private void ShowHint(string message)
    {
        GameUI gameUI = GameUI.Instance;
        HintMessageController hintMessage = gameUI != null ? gameUI.HintMessageController : null;
        if (hintMessage == null)
        {
            Debug.LogWarning("找不到共用提示，請確認 GameUI 子階層中的 HintMessageController。", this);
            return;
        }

        hintMessage.Show(message);
    }

    private void UpdateSprite()
    {
        Sprite targetSprite = IsOpened ? openedSprite : (isUnlocked ? unlockedSprite : lockedSprite);
        // 圖片或 Renderer 未設定時保留原外觀，不影響狀態與對話。
        if (spriteRenderer != null && targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
        }
    }
}
