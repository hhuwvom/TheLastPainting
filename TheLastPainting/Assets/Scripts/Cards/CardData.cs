using UnityEngine;

/// <summary>
/// 卡牌固定資料，不保存玩家持有數量或遊玩狀態。
/// </summary>
[CreateAssetMenu(fileName = "CardData_NewCard", menuName = "The Last Painting/Card Data")]
public class CardData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField, TextArea(3, 8)] private string description;
    [SerializeField] private Sprite artwork;
    [SerializeField] private bool canDiscard = false;

    // 遊戲程式只讀取資料；內容由製作者在資產的 Inspector 編輯。
    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Artwork => artwork;
    public bool CanDiscard => canDiscard;
}
