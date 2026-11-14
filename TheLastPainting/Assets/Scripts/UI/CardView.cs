using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 將傳入的卡牌資料顯示在 UI，不負責背包或卡牌使用。
/// </summary>
[DisallowMultipleComponent]
public class CardView : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [field: SerializeField]
    public CardData CardData { get; private set; } = null;

    [SerializeField] private Image artworkImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    private enum DragMode { None, Scroll, Card }
    private DragMode dragMode;
    private int dragPointerId;
    private ScrollRect parentScrollRect;
    private CardDragController dragController;
    private PointerEventData dragEvent;

    private void Awake()
    {
        // 可在 Inspector 預先指定；沒有指定時等待外部傳入資料。
        if (CardData != null)
        {
            SetData(CardData);
        }
    }

    public void SetData(CardData cardData)
    {
        CancelDragGesture();
        CardData = cardData;

        // 各欄位皆可選；傳入 null 時只清空已綁定的 UI。
        if (nameText != null)
        {
            nameText.text = cardData != null ? cardData.DisplayName : string.Empty;
        }

        if (descriptionText != null)
        {
            descriptionText.text = cardData != null ? cardData.Description : string.Empty;
        }

        if (artworkImage != null)
        {
            artworkImage.sprite = cardData != null ? cardData.Artwork : null;

            // 沒有插畫時不顯示 Image 的空白底圖，保留原本卡框。
            artworkImage.enabled = artworkImage.sprite != null;
        }
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (IsTransitioning())
        {
            return;
        }

        if (dragMode == DragMode.None && eventData.button == PointerEventData.InputButton.Left)
        {
            // 卡面成為拖曳接收者後，需明確把初始化事件交給父層 ScrollRect。
            ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
            if (scrollRect != null && scrollRect.isActiveAndEnabled)
            {
                scrollRect.OnInitializePotentialDrag(eventData);
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isActiveAndEnabled || IsTransitioning() || dragMode != DragMode.None ||
            eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        GameUI gameUI = GameUI.Instance;
        if (gameUI != null &&
            ((gameUI.CardCollectionEffect != null && gameUI.CardCollectionEffect.IsPlaying) ||
             (gameUI.CardDragController != null && gameUI.CardDragController.IsDragging)))
        {
            return;
        }

        Vector2 movement = eventData.position - eventData.pressPosition;
        parentScrollRect = GetComponentInParent<ScrollRect>();
        if (Mathf.Abs(movement.x) >= Mathf.Abs(movement.y))
        {
            // 水平優先（含 45 度平手）；一旦選定就不再改變此次手勢。
            if (parentScrollRect == null || !parentScrollRect.isActiveAndEnabled)
            {
                return;
            }

            dragMode = DragMode.Scroll;
            dragPointerId = eventData.pointerId;
            dragEvent = eventData;
            parentScrollRect.OnBeginDrag(eventData);
        }
        else
        {
            dragController = gameUI != null ? gameUI.CardDragController : null;
            if (dragController == null || !dragController.BeginDrag(this, eventData))
            {
                return;
            }

            if (parentScrollRect != null)
            {
                parentScrollRect.StopMovement();
            }

            dragMode = DragMode.Card;
            dragPointerId = eventData.pointerId;
            dragEvent = eventData;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsTransitioning())
        {
            CancelDragGesture();
            return;
        }

        if (dragMode == DragMode.None || dragPointerId != eventData.pointerId)
        {
            return;
        }

        dragEvent = eventData;
        if (dragMode == DragMode.Scroll && parentScrollRect != null)
        {
            parentScrollRect.OnDrag(eventData);
        }
        else if (dragMode == DragMode.Card && dragController != null)
        {
            dragController.MoveDrag(this, eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragMode != DragMode.None && dragPointerId == eventData.pointerId)
        {
            dragEvent = eventData;
            FinishGesture(IsTransitioning());
        }
    }

    public void CancelDragGesture()
    {
        FinishGesture(true);
    }

    private bool IsTransitioning()
    {
        SceneTransitionController transition = SceneTransitionController.Instance;
        return transition != null && transition.IsTransitioning;
    }

    private void FinishGesture(bool cancelled)
    {
        DragMode previousMode = dragMode;
        ScrollRect scrollRect = parentScrollRect;
        CardDragController controller = dragController;
        PointerEventData eventData = dragEvent;
        dragMode = DragMode.None;
        parentScrollRect = null;
        dragController = null;
        dragEvent = null;

        if (previousMode == DragMode.Scroll && scrollRect != null && eventData != null)
        {
            scrollRect.OnEndDrag(eventData);
            if (cancelled)
            {
                scrollRect.StopMovement();
            }
        }
        else if (previousMode == DragMode.Card && controller != null)
        {
            if (cancelled)
            {
                controller.CancelDrag(this);
            }
            else
            {
                controller.EndDrag(this, eventData);
            }
        }
    }

    private void OnDisable()
    {
        CancelDragGesture();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            CancelDragGesture();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            CancelDragGesture();
        }
    }
}
