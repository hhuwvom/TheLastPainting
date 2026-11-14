using UnityEngine;

/// <summary>
/// 管理神祕畫作的狀態與顯示物件，不處理卡牌判斷或消耗。
/// 請掛在保持啟用的畫作根物件，將兩種外觀放在不同子物件下。
/// </summary>
[DisallowMultipleComponent]
public class MysteryPainting : MonoBehaviour
{
    private enum PaintingState
    {
        Dark,
        Revealed
    }

    [SerializeField] private PaintingState state = PaintingState.Dark;
    [SerializeField] private GameObject darkObject;
    [SerializeField] private GameObject revealedObject;

    private void Awake()
    {
        // Play 時以 Inspector 狀態為準，不依賴物件原本的 Active 設定。
        RefreshVisual();
    }

    public void Reveal()
    {
        if (state == PaintingState.Revealed)
        {
            return;
        }

        state = PaintingState.Revealed;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        // 未指定的外觀安全略過；每種外觀可以包含多個圖片或效果元件。
        if (darkObject != null)
        {
            darkObject.SetActive(state == PaintingState.Dark);
        }

        if (revealedObject != null)
        {
            revealedObject.SetActive(state == PaintingState.Revealed);
        }
    }
}
