using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 比對接受的卡牌，確認背包資料後才執行成功事件。
/// 可掛在接收放牌的 Collider2D 同一物件或其父物件上。
/// </summary>
[DisallowMultipleComponent]
public class CardDropTarget : MonoBehaviour, ICardDropHandler
{
    [SerializeField] private CardData acceptedCard;
    [SerializeField] private bool consumeOnSuccess = true;
    [SerializeField] private UnityEvent onSuccess = new UnityEvent();

    private bool processing;
    private MonoBehaviour[] successHandlers;

    private void Awake()
    {
        // 與 ClickableObject 一致，只快取同物件的 Handler，不搜尋父子物件。
        var foundHandlers = new List<MonoBehaviour>();
        foreach (MonoBehaviour component in GetComponents<MonoBehaviour>())
        {
            if (component is ICardDropSuccessHandler)
            {
                foundHandlers.Add(component);
            }
        }

        successHandlers = foundHandlers.ToArray();
    }

    // 只更新接受條件；Hover 與正式投放都由 CanAccept 讀取同一份設定。
    public void SetAcceptedCard(CardData cardData)
    {
        acceptedCard = cardData;
    }

    public void SetConsumeOnSuccess(bool consume)
    {
        consumeOnSuccess = consume;
    }

    public bool CanAccept(CardData cardData)
    {
        if (!isActiveAndEnabled || processing || cardData == null || cardData != acceptedCard)
        {
            return false;
        }

        GameData gameData = GameData.Instance;
        CardInventory inventory = gameData != null ? gameData.CardInventory : null;
        return inventory != null && inventory.ContainsCard(cardData);
    }

    public bool TryApplyCard(CardData cardData)
    {
        if (!CanAccept(cardData))
        {
            return false;
        }

        GameData gameData = GameData.Instance;
        CardInventory inventory = gameData != null ? gameData.CardInventory : null;
        if (inventory == null)
        {
            Debug.LogError("無法使用卡牌，請確認 GameData 子階層中的 CardInventory。", this);
            return false;
        }

        // 事件可能銷毀目標或切場景，先保存本次所需參照與狀態。
        UnityEvent successEvent = onSuccess;
        MonoBehaviour[] handlers = successHandlers;
        bool shouldConsume = consumeOnSuccess;
        bool consumed = false;
        processing = true;
        try
        {
            if (shouldConsume)
            {
                // 暫緩通知 UI，避免成功事件前因同步回呼而改變場景。
                consumed = inventory.TryRemoveCard(cardData, false);
                if (!consumed)
                {
                    return false;
                }
            }
            else if (!inventory.ContainsCard(cardData))
            {
                return false;
            }

            // Interface 先於 Inspector 事件，使用本次卡牌，而非可能已改變的 acceptedCard。
            // 回呼可停用或銷毀本目標，之後只使用預先保存的參照。
            foreach (MonoBehaviour handler in handlers)
            {
                if (handler != null && handler.isActiveAndEnabled)
                {
                    ((ICardDropSuccessHandler)handler).OnCardDropSuccess(cardData);
                }
            }

            successEvent.Invoke();
            return true;
        }
        finally
        {
            try
            {
                // 即使成功事件停用／銷毀本物件或拋出例外，已消耗的資料仍需同步 UI。
                if (consumed && inventory != null)
                {
                    inventory.NotifyChanged();
                }
            }
            finally
            {
                // 保持處理鎖到通知結束，避免同一次使用被回呼重入。
                if (this != null)
                {
                    processing = false;
                }
            }
        }
    }
}
