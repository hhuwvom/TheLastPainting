using UnityEditor;
using UnityEngine;

/// <summary>
/// 僅供 Editor 開發測試，不將選取的卡牌儲存到背包元件。
/// </summary>
[CustomEditor(typeof(CardInventory))]
public class CardInventoryEditor : Editor
{
    private CardData cardData;

    public override void OnInspectorGUI()
    {
        // 保留所有既有及未來新增的序列化欄位。
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Debug Tools", EditorStyles.boldLabel);
        cardData = (CardData)EditorGUILayout.ObjectField("Card Data", cardData, typeof(CardData), false);

        CardInventory inventory = (CardInventory)target;
        // 只允許操作 Play Mode 中的場景實例，不操作 Project 裡的 Prefab。
        using (new EditorGUI.DisabledScope(!Application.IsPlaying(inventory.gameObject) || cardData == null))
        {
            if (GUILayout.Button("Add Card"))
            {
                // 預設立即通知 UI；容量判斷仍由背包負責，不播放收集動畫。
                if (!inventory.TryAddCard(cardData))
                {
                    Debug.LogWarning(inventory.InventoryFullMessage, inventory);
                }
            }
        }
    }
}
