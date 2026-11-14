using UnityEngine;

/// <summary>
/// 讀取既有拖曳狀態，控制垃圾桶 UI 顯隱；請掛在保持啟用的 UI 物件上。
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class CardDiscardUIController : MonoBehaviour
{
    [SerializeField] private GameObject discardUI;

    private void Awake()
    {
        if (discardUI != null && transform.IsChildOf(discardUI.transform))
        {
            Debug.LogError("CardDiscardUIController 不可掛在 Discard UI 本身或其子物件，請放在保持啟用的 UI 物件上。", this);
            discardUI = null;
        }

        SetVisible(false);
    }

    private void LateUpdate()
    {
        // 從共用實例取得，不保存可能屬於重複場景 UI 的參照。
        GameUI gameUI = GameUI.Instance;
        CardDragController cardDragController = gameUI != null ? gameUI.CardDragController : null;

        // 等本幀 EndDrag 先完成資料處理，才隱藏接收目標；並早於游標判斷更新。
        SetVisible(cardDragController != null && cardDragController.isActiveAndEnabled &&
            cardDragController.IsDragging && cardDragController.DraggedCard != null &&
            cardDragController.DraggedCard.CanDiscard);
    }

    private void OnDisable()
    {
        SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        if (discardUI != null && discardUI.activeSelf != visible)
        {
            discardUI.SetActive(visible);
        }
    }
}
