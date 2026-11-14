/// <summary>
/// 接收放到場景或 UI 目標上的卡牌，回傳是否成功套用。
/// </summary>
public interface ICardDropHandler
{
    // 只檢查條件，不消耗卡牌或觸發事件，供 Hover 與正式投放共用。
    bool CanAccept(CardData cardData);
    bool TryApplyCard(CardData cardData);
}
