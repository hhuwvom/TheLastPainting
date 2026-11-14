using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 管理畫作入口的狀態、外觀與點擊提示；卡牌判斷和消耗交由 CardDropTarget。
/// 請與 ClickableObject 掛在保持啟用的根物件，指定共用的 SpriteRenderer 顯示外觀。
/// </summary>
[DisallowMultipleComponent]
public class PortalPainting : MonoBehaviour, IClickableEventHandler
{
    private enum PaintingState
    {
        Unfinished,
        Completed,
        Opened
    }

    [SerializeField] private PaintingState state = PaintingState.Unfinished;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite unfinishedSprite;
    [SerializeField] private Sprite completedSprite;
    [SerializeField] private Sprite openedSprite;
    [SerializeField] private CardDropTarget cardDropTarget;
    [SerializeField] private UnityEvent onEnter = new UnityEvent();

    [SerializeField, TextArea] private string unfinishedMessage = "這似乎是一幅尚未完成的畫作。";
    [SerializeField, TextArea] private string completedMessage = "畫筆自行在畫布上揮動，原本未完成的門逐漸有了色彩。";
    [SerializeField, TextArea] private string openedMessage = "畫中的門竟然打開了，另一端似乎是一間畫室。";

    private void Awake()
    {
        // 優先使用 Inspector 指定的目標，未指定時只找同一個物件。
        if (cardDropTarget == null)
        {
            cardDropTarget = GetComponent<CardDropTarget>();
        }

        RefreshVisual();
    }

    public void Complete()
    {
        if (state != PaintingState.Unfinished)
        {
            return;
        }

        state = PaintingState.Completed;
        RefreshVisual();
        ShowHint(completedMessage);
    }

    public void OnClick()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        switch (state)
        {
            case PaintingState.Unfinished:
                ShowHint(unfinishedMessage);
                return;
            case PaintingState.Completed:
                // 本次只開門；下一次點擊才觸發進入事件。
                state = PaintingState.Opened;
                RefreshVisual();
                ShowHint(openedMessage);
                return;
            case PaintingState.Opened:
                // 事件可能切場景或銷毀物件，之後不再存取畫作。
                onEnter.Invoke();
                return;
        }
    }

    private void RefreshVisual()
    {
        // 初始化與狀態更新都同步投放功能；Collider 保留供一般點擊使用。
        if (cardDropTarget != null)
        {
            cardDropTarget.enabled = state == PaintingState.Unfinished;
        }

        Sprite targetSprite = state == PaintingState.Opened ? openedSprite :
            (state == PaintingState.Completed ? completedSprite : unfinishedSprite);
        // 未指定 Renderer 或對應圖片時保留原圖，不影響狀態與互動。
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
