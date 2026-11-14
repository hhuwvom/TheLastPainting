using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 保存本次遊玩的持有卡牌，不負責卡面或使用規則。
/// </summary>
[DisallowMultipleComponent]
public class CardInventory : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxCapacity = 13;
    [SerializeField] private string inventoryFullMessage = "背包已滿";

    private readonly List<CardData> cards = new List<CardData>();

    public IReadOnlyList<CardData> Cards => cards.AsReadOnly();
    public int Count => cards.Count;
    public int MaxCapacity => Mathf.Max(1, maxCapacity);
    public bool IsFull => Count >= MaxCapacity;
    public string InventoryFullMessage => inventoryFullMessage;
    public event Action Changed;

    public void AddCard(CardData cardData)
    {
        // 保留單參數版本，讓既有 Inspector 事件繼續使用。
        AddCard(cardData, true);
    }

    public void AddCard(CardData cardData, bool notifyChanged)
    {
        // 保留既有入口；所有新增都由 TryAddCard 統一檢查容量。
        TryAddCard(cardData, notifyChanged);
    }

    public bool TryAddCard(CardData cardData, bool notifyChanged = true)
    {
        if (cardData == null || IsFull)
        {
            return false;
        }

        // 同一份 CardData 可以持有多張，每張各占一筆。
        cards.Add(cardData);
        if (notifyChanged)
        {
            NotifyChanged();
        }

        return true;
    }

    // 延後呈現時，可由外部效果元件於動畫結束後呼叫。
    public void NotifyChanged()
    {
        Changed?.Invoke();
    }

    public void RemoveCard(CardData cardData)
    {
        // 保留原方法供既有 Inspector 事件使用。
        TryRemoveCard(cardData);
    }

    public bool ContainsCard(CardData cardData)
    {
        return cardData != null && cards.Contains(cardData);
    }

    public bool TryRemoveCard(CardData cardData, bool notifyChanged = true)
    {
        // 只移除第一筆相同資產，回傳實際結果，不先執行成功事件。
        if (cardData == null || !cards.Remove(cardData))
        {
            return false;
        }

        if (notifyChanged)
        {
            NotifyChanged();
        }

        return true;
    }
}
