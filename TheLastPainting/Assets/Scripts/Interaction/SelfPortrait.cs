using UnityEngine;

/// <summary>
/// 自畫像彩蛋的狀態、外觀與提示；卡牌驗證及消耗由 CardDropTarget 負責。
/// 請與 ClickableObject 掛在同物件，透過 On Success 呼叫 Scare。
/// </summary>
[DisallowMultipleComponent]
public class SelfPortrait : MonoBehaviour, IClickableEventHandler
{
    private enum PortraitState
    {
        Normal,
        Scared
    }

    [SerializeField] private PortraitState state = PortraitState.Normal;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite scaredSprite;
    [SerializeField] private CardDropTarget cardDropTarget;

    [SerializeField, TextArea] private string normalMessage = "這似乎是畫家本人的自畫像，看起來相當注重自己的儀容。";
    [SerializeField, TextArea] private string fireMessage = "不小心丟下的火焰把假髮燒掉後，人物呈現出真實的樣貌。";
    [SerializeField, TextArea] private string scaredMessage = "看來畫家並不希望別人知道這個秘密。";

    private void Awake()
    {
        if (cardDropTarget == null)
        {
            cardDropTarget = GetComponent<CardDropTarget>();
        }

        // 初始化只更新外觀與投放狀態，不顯示成功提示。
        RefreshVisual();
    }

    public void Scare()
    {
        if (state == PortraitState.Scared)
        {
            return;
        }

        state = PortraitState.Scared;
        RefreshVisual();
        ShowHint(fireMessage);
    }

    public void OnClick()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        ShowHint(state == PortraitState.Scared ? scaredMessage : normalMessage);
    }

    private void RefreshVisual()
    {
        // 只停用投放元件，保留 ClickableObject 與 Collider 供點擊。
        if (cardDropTarget != null)
        {
            cardDropTarget.enabled = state == PortraitState.Normal;
        }

        Sprite targetSprite = state == PortraitState.Scared ? scaredSprite : normalSprite;
        if (spriteRenderer != null && targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
        }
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
}
