using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PointerInputController : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask clickableLayers;
    [SerializeField] private Texture2D magnifierCursor;
    [SerializeField] private Vector2 cursorHotspot;
    [SerializeField] private Texture2D cardUsableCursor;
    [SerializeField] private Vector2 cardUsableHotspot;

    private enum CursorState
    {
        Default,
        Magnifier,
        CardUsable
    }

    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private CursorState currentCursor;

    private void Awake()
    {
        // 未手動指定攝影機時，使用標記為 MainCamera 的攝影機。
        if (sceneCamera == null)
        {
            sceneCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (IsTransitioning())
        {
            return;
        }

        // 觸控與滑鼠採互斥分支，避免觸控模擬滑鼠後重複派發。
        if (Input.touchCount > 0)
        {
            Debug.Log("Input touchCount = " + Input.touchCount);
            
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    TryClick(touch.position, touch.fingerId);
                }
            }

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            TryClick(Input.mousePosition, -1);
        }
    }

    private void LateUpdate()
    {
        // 等 EventSystem 處理完本幀的拖曳，再決定滑鼠游標；手機不做 Hover。
        if (IsTransitioning() || Application.isMobilePlatform || !Application.isFocused ||
            !Input.mousePresent || Input.touchCount > 0)
        {
            SetCursorState(CursorState.Default);
            return;
        }

        GameUI gameUI = GameUI.Instance;
        if (gameUI != null && gameUI.CardDragController != null && gameUI.CardDragController.IsDragging)
        {
            // 拖曳期間只判斷可投放目標，不顯示放大鏡。
            SetCursorState(gameUI.CardDragController.CanDropAt(this, Input.mousePosition)
                ? CursorState.CardUsable : CursorState.Default);
            return;
        }

        SetCursorState(TryGetClickable(Input.mousePosition, -1, out _)
            ? CursorState.Magnifier : CursorState.Default);
    }

    private void SetCursorState(CursorState state)
    {
        Texture2D texture = null;
        Vector2 hotspot = Vector2.zero;
        if (state == CursorState.Magnifier)
        {
            texture = magnifierCursor;
            hotspot = cursorHotspot;
        }
        else if (state == CursorState.CardUsable)
        {
            texture = cardUsableCursor;
            hotspot = cardUsableHotspot;
        }

        // 缺少圖片就回到預設，避免拖曳時意外沿用放大鏡。
        if (texture == null)
        {
            state = CursorState.Default;
            hotspot = Vector2.zero;
        }

        if (currentCursor == state)
        {
            return;
        }

        Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
        currentCursor = state;
    }

    private void OnDisable()
    {
        SetCursorState(CursorState.Default);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SetCursorState(CursorState.Default);
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            SetCursorState(CursorState.Default);
        }
    }

    private void TryClick(Vector2 screenPosition, int pointerId)
    {
        if (TryGetClickable(screenPosition, pointerId, out ClickableObject clickable))
        {
            clickable.Click();
        }
    }

    private bool TryGetClickable(Vector2 screenPosition, int pointerId, out ClickableObject clickable)
    {
        clickable = null;
        if (!TryGetSceneHit(screenPosition, pointerId, clickableLayers, out Collider2D hit))
        {
            return false;
        }

        // 點擊與 Hover 使用同一個最近父層；停用時不穿透改找其他目標。
        clickable = hit.GetComponentInParent<ClickableObject>();
        return clickable != null && clickable.isActiveAndEnabled;
    }

    // 點擊與卡牌拖放共用 UI 遮擋、攝影機檢查及場景座標轉換。
    public bool TryGetSceneHit(Vector2 screenPosition, int pointerId, LayerMask targetLayers, out Collider2D hit)
    {
        hit = null;
        if (IsTransitioning() || !isActiveAndEnabled || sceneCamera == null || !sceneCamera.isActiveAndEnabled)
        {
            return false;
        }

        // 本系統使用面向 XY 平面的正交攝影機；排除遊戲視窗外的輸入。
        if (!sceneCamera.orthographic || !sceneCamera.pixelRect.Contains(screenPosition))
        {
            return false;
        }

        if (IsOverUI(screenPosition, pointerId))
        {
            return false;
        }

        Vector3 worldPosition = sceneCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, sceneCamera.nearClipPlane));

        // 單一命中版本會回傳 Z 最小的 Collider2D，不另加入排序系統。
        hit = Physics2D.OverlapPoint(worldPosition, targetLayers);
        return hit != null;
    }

    private bool IsOverUI(Vector2 screenPosition, int pointerId)
    {
        return TryGetUIHit(screenPosition, pointerId, out _);
    }

    // 取最上層會阻擋場景的 UI，讓卡牌拖放也能使用同一份 Raycast 規則。
    public bool TryGetUIHit(Vector2 screenPosition, int pointerId, out GameObject hitObject)
    {
        hitObject = null;
        if (IsTransitioning())
        {
            return false;
        }

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        // 使用當次座標查詢，不依賴 EventSystem 本幀是否已更新指標狀態。
        var pointerData = new PointerEventData(eventSystem)
        {
            position = screenPosition,
            pointerId = pointerId
        };

        uiHits.Clear();
        eventSystem.RaycastAll(pointerData, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            // 只讓 Canvas UI 阻擋；不把 Physics Raycaster 的世界命中視為 UI。
            if (hit.module is GraphicRaycaster)
            {
                hitObject = hit.gameObject;
                return true;
            }
        }

        return false;
    }

    private bool IsTransitioning()
    {
        SceneTransitionController transition = SceneTransitionController.Instance;
        return transition != null && transition.IsTransitioning;
    }
}
