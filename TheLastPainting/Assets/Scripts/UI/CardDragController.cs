using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 管理單一指標的暫時拖曳卡面，放開時將卡牌交給場景目標。
/// 配對與是否消耗由目標決定，不在此處修改背包資料。
/// 請放在 GameUI 下保持啟用的獨立拖曳圖層。
/// </summary>
[DisallowMultipleComponent]
public class CardDragController : MonoBehaviour
{
    [SerializeField] private CardView cardViewPrefab;
    [SerializeField] private RectTransform dragRoot;
    [SerializeField] private LayerMask dropTargetLayers;

    public bool IsDragging { get; private set; }
    public CardData DraggedCard { get; private set; }

    private CardView sourceView;
    private CardView temporaryView;
    private RectTransform temporaryRect;
    private Scene sourceScene;
    private int pointerId;
    private Vector2 pointerPosition;

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        CancelDrag();
    }

    public bool BeginDrag(CardView source, PointerEventData eventData)
    {
        if (!isActiveAndEnabled || IsTransitioning() || IsDragging || source == null || !source.isActiveAndEnabled ||
            source.CardData == null || eventData.button != PointerEventData.InputButton.Left)
        {
            return false;
        }

        GameUI gameUI = GameUI.Instance;
        if (gameUI != null && gameUI.CardCollectionEffect != null && gameUI.CardCollectionEffect.IsPlaying)
        {
            return false;
        }

        if (cardViewPrefab == null || !(cardViewPrefab.transform is RectTransform) ||
            dragRoot == null || !dragRoot.gameObject.activeInHierarchy ||
            !TryGetLocalPosition(eventData.position, out Vector2 localPosition))
        {
            Debug.LogWarning("無法開始卡牌拖曳，請確認 Card View Prefab、Drag Root 與 Canvas 攝影機。", this);
            return false;
        }

        sourceView = source;
        sourceScene = source.gameObject.scene;
        DraggedCard = source.CardData;
        pointerId = eventData.pointerId;
        pointerPosition = eventData.position;
        IsDragging = true;

        try
        {
            temporaryView = Instantiate(cardViewPrefab, dragRoot, false);
            temporaryView.SetData(DraggedCard);
            foreach (Graphic graphic in temporaryView.GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }

            temporaryRect = (RectTransform)temporaryView.transform;
            temporaryRect.anchorMin = dragRoot.pivot;
            temporaryRect.anchorMax = dragRoot.pivot;
            temporaryRect.pivot = new Vector2(0.5f, 0.5f);
            temporaryRect.localRotation = Quaternion.identity;
            temporaryRect.localPosition = localPosition;
            temporaryView.gameObject.SetActive(true);
            return true;
        }
        catch (Exception exception)
        {
            CancelDrag();
            Debug.LogException(exception, this);
            return false;
        }
    }

    public void MoveDrag(CardView source, PointerEventData eventData)
    {
        if (!IsDragging || sourceView != source || pointerId != eventData.pointerId)
        {
            return;
        }

        pointerPosition = eventData.position;
        UpdateVisual();
    }

    public void EndDrag(CardView source, PointerEventData eventData)
    {
        if (!IsDragging || sourceView != source || eventData == null || pointerId != eventData.pointerId)
        {
            return;
        }

        if (IsCancelledTouch(eventData.pointerId))
        {
            CancelDrag();
            return;
        }

        // 放開前再次驗證來源，避免在最後一幀已失效的卡面觸發目標。
        pointerPosition = eventData.position;
        UpdateVisual();
        if (!IsDragging)
        {
            return;
        }

        CardData cardData = DraggedCard;
        PointerInputController input = FindAnyObjectByType<PointerInputController>();
        TryGetDropReceiver(input, eventData.position, eventData.pointerId, out MonoBehaviour receiver);

        // 先清理：目標事件可能移除卡牌、重排 UI 或切場景。
        CancelDrag();
        if (receiver == null || !receiver.isActiveAndEnabled)
        {
            return;
        }

        try
        {
            // bool 結果保留為後續成功／失敗視覺效果的接點，本次不播放效果。
            ((ICardDropHandler)receiver).TryApplyCard(cardData);
        }
        catch (Exception exception)
        {
            // 此時場景或目標可能已被事件銷毀，不再讀取其參照。
            Debug.LogException(exception);
        }
    }

    // 供游標查詢，不執行投放、不修改背包，也不操作游標。
    public bool CanDropAt(PointerInputController input, Vector2 screenPosition)
    {
        return IsDragging &&
            TryGetDropReceiver(input, screenPosition, pointerId, out MonoBehaviour receiver) &&
            ((ICardDropHandler)receiver).CanAccept(DraggedCard);
    }

    private bool TryGetDropReceiver(PointerInputController input, Vector2 screenPosition,
        int releasedPointerId, out MonoBehaviour receiver)
    {
        receiver = null;
        if (IsTransitioning())
        {
            return false;
        }

        if (input == null)
        {
            return false;
        }

        if (input.TryGetUIHit(screenPosition, releasedPointerId, out GameObject uiHit))
        {
            // UI 沒有接收者也不能穿透，避免投放到視覺上被遮住的場景物件。
            return TryGetReceiver(uiHit.transform, out receiver);
        }

        if (!input.TryGetSceneHit(
            screenPosition, releasedPointerId, dropTargetLayers, out Collider2D hit))
        {
            return false;
        }

        return TryGetReceiver(hit.transform, out receiver);
    }

    private bool IsTransitioning()
    {
        SceneTransitionController transition = SceneTransitionController.Instance;
        return transition != null && transition.IsTransitioning;
    }

    private bool TryGetReceiver(Transform hitTransform, out MonoBehaviour receiver)
    {
        receiver = null;
        // Hover 與 Drop 共用同一個目標；從命中 UI 或 Collider 向上找。
        foreach (MonoBehaviour component in hitTransform.GetComponentsInParent<MonoBehaviour>())
        {
            if (component != null && component.isActiveAndEnabled && component is ICardDropHandler)
            {
                receiver = component;
                return true;
            }
        }

        return false;
    }

    private bool IsCancelledTouch(int releasedPointerId)
    {
        // Legacy EventSystem 也會在觸控取消時送 EndDrag，不能將它當成成功放開。
        if (releasedPointerId >= 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.fingerId == releasedPointerId)
                {
                    return touch.phase == TouchPhase.Canceled;
                }
            }
        }

        return false;
    }

    public void CancelDrag(CardView source)
    {
        if (IsDragging && sourceView == source)
        {
            CancelDrag();
        }
    }

    public void CancelDrag()
    {
        CardView previousSource = sourceView;
        CardView previousTemporary = temporaryView;

        // 先清狀態，避免卡面停用回呼再次進入清理。
        IsDragging = false;
        DraggedCard = null;
        sourceView = null;
        temporaryView = null;
        temporaryRect = null;

        if (previousTemporary != null)
        {
            previousTemporary.gameObject.SetActive(false);
            Destroy(previousTemporary.gameObject);
        }

        if (previousSource != null)
        {
            previousSource.CancelDragGesture();
        }
    }

    private void Update()
    {
        if (IsDragging)
        {
            // 即使指標沒移動，也要因應視窗縮放與來源失效。
            UpdateVisual();
        }
    }

    private void UpdateVisual()
    {
        if (sourceView == null || !sourceView.isActiveAndEnabled || sourceView.CardData != DraggedCard ||
            !sourceScene.isLoaded || sourceView.gameObject.scene != sourceScene ||
            temporaryView == null || !temporaryView.gameObject.activeInHierarchy || temporaryRect == null ||
            dragRoot == null || !dragRoot.gameObject.activeInHierarchy ||
            !TryGetLocalPosition(pointerPosition, out Vector2 position))
        {
            CancelDrag();
            return;
        }

        temporaryRect.localPosition = position;
    }

    private bool TryGetLocalPosition(Vector2 screenPosition, out Vector2 localPosition)
    {
        localPosition = default;
        Canvas canvas = dragRoot != null ? dragRoot.GetComponentInParent<Canvas>() : null;
        if (canvas == null)
        {
            return false;
        }

        canvas = canvas.rootCanvas;
        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay && camera == null)
        {
            return false;
        }

        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragRoot, screenPosition, camera, out localPosition);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            CancelDrag();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            CancelDrag();
        }
    }

    private void OnActiveSceneChanged(Scene previous, Scene next)
    {
        CancelDrag();
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (IsDragging && sourceScene == scene)
        {
            CancelDrag();
        }
    }
}
