using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PointerInputController : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask clickableLayers;

    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private void Update()
    {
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

    private void TryClick(Vector2 screenPosition, int pointerId)
    {
        if (sceneCamera == null || !sceneCamera.isActiveAndEnabled)
        {
            return;
        }

        // 本系統使用面向 XY 平面的正交攝影機；排除遊戲視窗外的輸入。
        if (!sceneCamera.orthographic || !sceneCamera.pixelRect.Contains(screenPosition))
        {
            return;
        }

        if (IsOverUI(screenPosition, pointerId))
        {
            return;
        }

        Vector3 worldPosition = sceneCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, sceneCamera.nearClipPlane));

        // 單一命中版本會回傳 Z 最小的 Collider2D，不另加入排序系統。
        Collider2D hit = Physics2D.OverlapPoint(worldPosition, clickableLayers);
        if (hit != null && hit.TryGetComponent(out ClickableObject clickable))
        {
            clickable.Click();
        }
    }

    private bool IsOverUI(Vector2 screenPosition, int pointerId)
    {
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
                return true;
            }
        }

        return false;
    }
}
