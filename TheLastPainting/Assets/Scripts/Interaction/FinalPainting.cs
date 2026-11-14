using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 管理最終畫作的階段、外觀與延遲完成事件，不直接操作背包。
/// 請與 ClickableObject、CardDropTarget 掛在同物件，指定 Canvas 子物件的 Renderer。
/// </summary>
[DisallowMultipleComponent]
public class FinalPainting : MonoBehaviour, IClickableEventHandler, ICardDropSuccessHandler
{
    private enum PaintingState
    {
        Unfinished,
        Prepared,
        Completed
    }

    [SerializeField] private PaintingState state = PaintingState.Unfinished;
    [SerializeField] private SpriteRenderer canvasSpriteRenderer;
    [SerializeField] private Sprite unfinishedSprite;
    [SerializeField] private Sprite preparedSprite;
    [SerializeField] private Sprite completedSprite;
    [SerializeField] private CardData memoryPigment;
    [SerializeField] private CardData artistBrush;
    [SerializeField] private CardDropTarget cardDropTarget;
    [SerializeField, Min(0f)] private float completionDelay = 4f;
    [SerializeField] private UnityEvent onCompleted = new UnityEvent();

    [SerializeField, TextArea] private string unfinishedMessage = "這幅畫似乎還缺少某種特殊的顏料。";
    [SerializeField, TextArea] private string preparedPigmentMessage = "記憶顏料逐漸融入畫布，彷彿喚醒了沉睡已久的回憶。";
    [SerializeField, TextArea] private string preparedMessage = "顏料已經準備好了，只差最後幾筆。";
    [SerializeField, TextArea] private string completedPaintingMessage = "最後一筆落下，畫家未完成的心願終於實現了。";

    private Coroutine completionRoutine;
    private bool completionInvoked;

    private void Awake()
    {
        if (!HasRequiredReferences())
        {
            Debug.LogWarning("請指定最終畫作的 Canvas SpriteRenderer、三張 Sprite、Memory Pigment、Artist Brush 與 Card Drop Target；配置不完整時停用投放。", this);
        }

        RefreshVisual();
        RefreshDropTarget();
        // 初始 Completed 只更新外觀與投放狀態，不啟動延遲或完成事件。
    }

    public void OnCardDropSuccess(CardData cardData)
    {
        ApplyAcceptedCard();
    }

    public void ApplyAcceptedCard()
    {
        if (state == PaintingState.Completed)
        {
            return;
        }

        if (!isActiveAndEnabled || !HasRequiredReferences())
        {
            RefreshDropTarget();
            return;
        }

        if (state == PaintingState.Unfinished)
        {
            state = PaintingState.Prepared;
            RefreshVisual();
            RefreshDropTarget();
            ShowHint(preparedPigmentMessage);
            return;
        }

        if (state == PaintingState.Prepared)
        {
            state = PaintingState.Completed;
            RefreshVisual();
            RefreshDropTarget();
            ShowHint(completedPaintingMessage);
            completionRoutine = StartCoroutine(InvokeCompletedAfterDelay());
        }
    }

    public void OnClick()
    {
        // 完成後不再顯示點擊提示，保留完成畫作訊息與既有轉場延遲。
        if (!isActiveAndEnabled || state == PaintingState.Completed)
        {
            return;
        }

        string message = state == PaintingState.Prepared ? preparedMessage : unfinishedMessage;
        ShowHint(message);
    }

    private IEnumerator InvokeCompletedAfterDelay()
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, completionDelay));

        completionRoutine = null;
        if (completionInvoked || state != PaintingState.Completed || !isActiveAndEnabled)
        {
            yield break;
        }

        // 先記錄已觸發；事件可能停用、銷毀物件或切場景，之後不再存取畫作。
        completionInvoked = true;
        onCompleted.Invoke();
    }

    private void RefreshVisual()
    {
        Sprite targetSprite = state == PaintingState.Completed ? completedSprite :
            (state == PaintingState.Prepared ? preparedSprite : unfinishedSprite);
        if (canvasSpriteRenderer != null && targetSprite != null)
        {
            canvasSpriteRenderer.sprite = targetSprite;
        }
    }

    private void RefreshDropTarget()
    {
        if (cardDropTarget == null)
        {
            return;
        }

        CardData acceptedCard = state == PaintingState.Unfinished ? memoryPigment :
            (state == PaintingState.Prepared ? artistBrush : null);
        cardDropTarget.SetAcceptedCard(acceptedCard);
        cardDropTarget.SetConsumeOnSuccess(state == PaintingState.Unfinished);
        cardDropTarget.enabled = isActiveAndEnabled && HasRequiredReferences() &&
            state != PaintingState.Completed;
    }

    private bool HasRequiredReferences()
    {
        return canvasSpriteRenderer != null && unfinishedSprite != null && preparedSprite != null &&
            completedSprite != null && memoryPigment != null && artistBrush != null && cardDropTarget != null;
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

    private void OnDisable()
    {
        if (completionRoutine != null)
        {
            StopCoroutine(completionRoutine);
            completionRoutine = null;
        }

        // 停用或離開場景時取消待執行的事件，重新啟用不會自動重播結局。
        if (cardDropTarget != null)
        {
            cardDropTarget.enabled = false;
        }
    }

    private void OnEnable()
    {
        RefreshDropTarget();
    }
}
