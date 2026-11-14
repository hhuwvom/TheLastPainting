using UnityEngine;

/// <summary>
/// 管理煉金裝置的階段、外觀與產出物，不直接操作背包。
/// 與 CardDropTarget 掛在同物件，成功消耗卡牌後透過介面收到通知。
/// </summary>
[DisallowMultipleComponent]
public class AlchemyDevice : MonoBehaviour, IClickableEventHandler, ICardDropSuccessHandler
{
    private enum AlchemyState
    {
        Empty,
        Loaded,
        Completed
    }

    [SerializeField] private AlchemyState state = AlchemyState.Empty;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite loadedSprite;
    [SerializeField] private Sprite completedSprite;
    [SerializeField] private CardData rawPigment;
    [SerializeField] private CardData fire;
    [SerializeField] private CardDropTarget cardDropTarget;
    [SerializeField] private GameObject memoryPigment;

    [SerializeField, TextArea] private string emptyMessage = "這似乎是一個用來調製特殊顏料的裝置。";
    [SerializeField, TextArea] private string loadedPigmentMessage = "顏料已經加入裝置，接下來似乎需要加熱。";
    [SerializeField, TextArea] private string loadedMessage = "只要適當加熱，或許就能完成顏料的調製。";
    [SerializeField, TextArea] private string completedAlchemyMessage = "煉金反應完成，裝置產生了散發金色光芒的顏料。";
    [SerializeField, TextArea] private string completedMessage = "記憶顏料已經調製完成。";

    private void Awake()
    {
        if (cardDropTarget == null)
        {
            cardDropTarget = GetComponent<CardDropTarget>();
        }

        if (!HasRequiredReferences())
        {
            Debug.LogWarning("請指定煉金裝置的 SpriteRenderer、三張 Sprite、Raw Pigment、Fire、Card Drop Target 與 Memory Pigment；配置不完整時停用投放。", this);
        }

        RefreshVisual();
        RefreshDropTarget();

        // 只在初始化或首次煉金完成時控制產出物，避免收集後刷新外觀又使其出現。
        if (memoryPigment != null)
        {
            memoryPigment.SetActive(state == AlchemyState.Completed);
        }
    }

    public void OnCardDropSuccess(CardData cardData)
    {
        ApplyAcceptedCard();
    }

    public void ApplyAcceptedCard()
    {
        if (state == AlchemyState.Completed)
        {
            return;
        }

        if (!HasRequiredReferences())
        {
            RefreshDropTarget();
            Debug.LogWarning("煉金裝置配置不完整，無法推進狀態，請確認 Inspector 參照。", this);
            return;
        }

        if (state == AlchemyState.Empty)
        {
            state = AlchemyState.Loaded;
            RefreshVisual();
            RefreshDropTarget();
            ShowHint(loadedPigmentMessage);
            return;
        }

        // 同一次成功事件只前進一階段；Completed 後不會再次產出。
        if (state == AlchemyState.Loaded)
        {
            state = AlchemyState.Completed;
            RefreshVisual();
            RefreshDropTarget();
            memoryPigment.SetActive(true);
            ShowHint(completedAlchemyMessage);
        }
    }

    public void OnClick()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        string message = state == AlchemyState.Completed ? completedMessage :
            (state == AlchemyState.Loaded ? loadedMessage : emptyMessage);
        ShowHint(message);
    }

    private void RefreshVisual()
    {
        Sprite targetSprite = state == AlchemyState.Completed ? completedSprite :
            (state == AlchemyState.Loaded ? loadedSprite : emptySprite);
        if (spriteRenderer != null && targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
        }
    }

    private void RefreshDropTarget()
    {
        if (cardDropTarget == null)
        {
            return;
        }

        CardData acceptedCard = state == AlchemyState.Empty ? rawPigment :
            (state == AlchemyState.Loaded ? fire : null);
        cardDropTarget.SetAcceptedCard(acceptedCard);
        cardDropTarget.enabled = HasRequiredReferences() && state != AlchemyState.Completed;
    }

    private bool HasRequiredReferences()
    {
        return spriteRenderer != null && emptySprite != null && loadedSprite != null &&
            completedSprite != null && rawPigment != null && fire != null &&
            cardDropTarget != null && memoryPigment != null;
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
