using UnityEngine;

/// <summary>
/// 點擊接線測試用元件；不包含正式對話或謎題邏輯。
/// </summary>
public class ClickEventProbe : MonoBehaviour, IClickableEventHandler
{
    public void OnClick()
    {
#if UNITY_EDITOR
        Alert();
#endif
    }

    // 在 ClickableObject 的 On Click 中接此方法，觀察事件先後順序。
    public void LogUnityEvent()
    {
#if UNITY_EDITOR
        Alert();
#endif
    }
    
    private void Alert()
    {
        Debug.Log($"UnityEvent： {name} 收到物件點擊。", this);
    }
}
