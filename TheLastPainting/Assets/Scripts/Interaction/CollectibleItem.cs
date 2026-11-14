using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 點擊後立即加入背包；效果完成後更新 UI，沒有可播放效果時立即更新。
/// </summary>
[DisallowMultipleComponent]
public class CollectibleItem : MonoBehaviour, IClickableEventHandler
{
    [SerializeField] private CardData cardData;
    [SerializeField] private bool hideAfterCollect = true;
    [SerializeField] private UnityEvent<CardData, Vector3> onCollected = new UnityEvent<CardData, Vector3>();

    private ClickableObject clickable;
    private bool collecting;

    private void Awake()
    {
        clickable = GetComponent<ClickableObject>();
    }

    public void OnClick()
    {
        if (!isActiveAndEnabled || collecting || clickable == null || !clickable.enabled)
        {
            return;
        }

        // 每次收集都從有效的 GameData 取得背包，避免引用已被刪除的場景副本。
        GameData gameData = GameData.Instance;
        CardInventory inventory = gameData != null ? gameData.CardInventory : null;
        if (cardData == null || inventory == null)
        {
            Debug.LogError("請指定物品的 Card Data，並確認 GameData 子階層中有 CardInventory。", this);
            return;
        }

        // 先確認資料確實加入，才允許鎖定物件、播放效果與隱藏來源。
        // UI 更新仍交給效果收尾；失敗不通知 UI，也不觸發收集事件。
        if (!inventory.TryAddCard(cardData, false))
        {
            if (inventory.IsFull)
            {
                GameUI hintUI = GameUI.Instance;
                if (hintUI != null && hintUI.HintMessageController != null)
                {
                    hintUI.HintMessageController.Show(inventory.InventoryFullMessage);
                }
            }

            return;
        }

        // 隱藏前保存起點與本次設定，避免完成通知讀到後來被修改的設定。
        Vector3 worldPosition = transform.position;
        bool hideSource = hideAfterCollect;
        collecting = true;

        bool completionHandled = false;
        void OnEffectFinished(bool completed)
        {
            if (completionHandled)
            {
                return;
            }

            completionHandled = true;
            if (this != null)
            {
                collecting = false;
            }
        }

        GameUI gameUI = GameUI.Instance;
        CardCollectionEffect effect = gameUI != null ? gameUI.CardCollectionEffect : null;
        bool effectStarted = false;

        try
        {
            // 效果入口立即鎖定 ClickableObject，Coroutine 至少下一幀才完成通知。
            effectStarted = effect != null &&
                effect.TryPlay(clickable, cardData, worldPosition, hideSource, OnEffectFinished);

            if (hideSource)
            {
                gameObject.SetActive(false);
            }

            // 保留既有收集事件；不要再把同一個動畫重複接到此事件。
            onCollected.Invoke(cardData, worldPosition);
        }
        finally
        {
            // 沒有效果或無法啟動也不影響收集，立即結束暫時狀態並補通知。
            if (!effectStarted)
            {
                OnEffectFinished(false);
                if (inventory != null)
                {
                    inventory.NotifyChanged();
                }
            }
        }
    }
}
