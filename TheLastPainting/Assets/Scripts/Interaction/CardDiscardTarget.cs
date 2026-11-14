using UnityEngine;

/// <summary>
/// 接收垃圾桶 UI 上的卡牌；可接收不代表一定允許丟棄。
/// UI 顯示控制由其他元件負責。
/// </summary>
[DisallowMultipleComponent]
public class CardDiscardTarget : MonoBehaviour, ICardDropHandler
{
    [SerializeField] private string cannotDiscardMessage = "此卡片無法丟棄";

    private bool processing;

    public bool CanAccept(CardData cardData)
    {
        if (!isActiveAndEnabled || processing || cardData == null)
        {
            return false;
        }

        // Hover 不檢查 CanDiscard，僅確認目標可接收且背包仍持有卡牌。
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

        // 最後一道資料防護：即使 UI 配置錯誤，也不能移除受保護的卡牌。
        if (!cardData.CanDiscard)
        {
            GameUI gameUI = GameUI.Instance;
            if (gameUI != null && gameUI.HintMessageController != null)
            {
                gameUI.HintMessageController.Show(cannotDiscardMessage);
            }

            return false;
        }

        GameData gameData = GameData.Instance;
        CardInventory inventory = gameData != null ? gameData.CardInventory : null;
        if (inventory == null)
        {
            return false;
        }

        processing = true;
        try
        {
            // 只移除持有清單中的一筆，沿用 Changed 更新 UI，不銷毀 CardData 資產。
            return inventory.TryRemoveCard(cardData);
        }
        finally
        {
            // UI 更新可能停用或銷毀目標，不再存取失效的 Unity 物件。
            if (this != null)
            {
                processing = false;
            }
        }
    }
}
