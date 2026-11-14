/// <summary>
/// 卡牌成功套用後收到通知；不負責驗證或消耗卡牌。
/// </summary>
public interface ICardDropSuccessHandler
{
    void OnCardDropSuccess(CardData cardData);
}
