using UnityEngine;

/// <summary>
/// 管理展示櫃的狀態與顯示物件，不處理卡牌判斷或消耗。
/// 請掛在保持啟用的根物件，將投放元件放在 Closed 外觀的子階層中。
/// </summary>
[DisallowMultipleComponent]
public class DisplayCabinet : MonoBehaviour
{
    private enum CabinetState
    {
        Closed,
        Opened
    }

    [SerializeField] private CabinetState state = CabinetState.Closed;
    [SerializeField] private GameObject closedObject;
    [SerializeField] private GameObject openedObject;

    private void Awake()
    {
        // Play 時以 Inspector 狀態為準，不依賴物件原本的 Active 設定。
        RefreshVisual();
    }

    public void Open()
    {
        if (state == CabinetState.Opened)
        {
            return;
        }

        state = CabinetState.Opened;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        // 關閉外觀停用時，其下的 CardDropTarget 與 Collider2D 也一起停用。
        if (closedObject != null)
        {
            closedObject.SetActive(state == CabinetState.Closed);
        }

        if (openedObject != null)
        {
            openedObject.SetActive(state == CabinetState.Opened);
        }
    }
}
