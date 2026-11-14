using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 顯示背包並控制卡牌欄；多餘卡面停用保留，下次優先重用。
/// 掛在保持啟用的卡牌 Canvas，不要掛在會收合的 TrayBody 上。
/// </summary>
[DisallowMultipleComponent]
public class CardInventoryPanel : MonoBehaviour
{
    [SerializeField] private CardView cardViewPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject trayBody;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Button toggleButton;
    [SerializeField] private Sprite expandedButtonSprite;
    [SerializeField] private Sprite collapsedButtonSprite;

    private readonly List<CardView> cardViews = new List<CardView>();
    // 保存實際訂閱的背包，停用時向同一個物件解除訂閱。
    private CardInventory inventory;

    private void Awake()
    {
        // 只隱藏卡牌區域，ToggleButton 留在區域外持續顯示。
        if (trayBody != null)
        {
            trayBody.SetActive(false);
        }

        UpdateToggleButtonImage();
    }

    private void OnEnable()
    {
        GameData gameData = GameData.Instance;
        inventory = gameData != null ? gameData.CardInventory : null;
        if (inventory != null)
        {
            inventory.Changed += Refresh;
        }
        else
        {
            Debug.LogError("找不到共用背包，請確認 GameData 及其子階層的 CardInventory。", this);
        }

        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(Toggle);
        }

        Refresh();
    }

    private void OnDisable()
    {
        CancelCardGestures();
        if (inventory != null)
        {
            inventory.Changed -= Refresh;
        }

        inventory = null;

        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveListener(Toggle);
        }
    }

    public void Toggle()
    {
        if (trayBody == null)
        {
            Debug.LogError("請先指定卡牌欄的 Tray Body。", this);
            return;
        }

        CancelCardGestures();
        trayBody.SetActive(!trayBody.activeSelf);
        UpdateToggleButtonImage();
        Refresh();
    }

    private void UpdateToggleButtonImage()
    {
        if (toggleButton == null || toggleButton.image == null || trayBody == null)
        {
            return;
        }

        // 依目前展開狀態切圖；未指定圖片時保留原圖。
        Sprite buttonSprite = trayBody.activeSelf ? expandedButtonSprite : collapsedButtonSprite;
        if (buttonSprite != null)
        {
            toggleButton.image.sprite = buttonSprite;
        }
    }

    public void Refresh()
    {
        // 收合時不更新卡面；下次展開會讀取最新的背包資料。
        if (trayBody == null || !trayBody.activeInHierarchy)
        {
            return;
        }

        if (inventory == null)
        {
            Debug.LogError("共用背包無法使用，請確認 GameData 的 CardInventory。", this);
            return;
        }

        if (cardViewPrefab == null || content == null || scrollRect == null)
        {
            Debug.LogError("請先綁定 Card View Prefab、Content 與 Scroll Rect。", this);
            return;
        }

        CancelCardGestures();
        IReadOnlyList<CardData> cards = inventory.Cards;
        for (int i = 0; i < cards.Count; i++)
        {
            // 卡面不夠才建立；既有卡面依背包順序重新指定資料。
            if (i >= cardViews.Count)
            {
                CardView newView = Instantiate(cardViewPrefab, content);
                cardViews.Add(newView);
            }

            CardView view = cardViews[i];
            view.SetData(cards[i]);
            view.gameObject.SetActive(true);
        }

        for (int i = cards.Count; i < cardViews.Count; i++)
        {
            // 停用後不參與 Layout Group 排列，仍保留供下次使用。
            cardViews[i].gameObject.SetActive(false);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scrollRect.StopMovement();
        scrollRect.horizontalNormalizedPosition = 0f;
    }

    private void CancelCardGestures()
    {
        foreach (CardView view in cardViews)
        {
            if (view != null)
            {
                view.CancelDragGesture();
            }
        }
    }
}
