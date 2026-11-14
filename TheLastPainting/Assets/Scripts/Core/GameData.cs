using UnityEngine;

/// <summary>
/// 共用資料根物件，管理唯一實例並快取自身子階層的資料元件。
/// 請掛在場景根物件上。
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-1000)]
public class GameData : MonoBehaviour
{
    private static GameData instance;

    public CardInventory CardInventory { get; private set; }

    public static GameData Instance
    {
        get
        {
            // 未登記或原實例已銷毀時，才被動搜尋；不自動建立物件。
            if (instance == null)
            {
                instance = FindAnyObjectByType<GameData>();
            }

            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        // 關閉 Domain Reload 時，進入遊戲仍須重設 static 參照。
        instance = null;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            // 先停用重複物件，避免等待 Destroy 時繼續運作。
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        // 即使先被 Instance getter 找到，登記的是自己就繼續保留。
        instance = this;

        CardInventory = GetData<CardInventory>();

        DontDestroyOnLoad(gameObject);
    }

    private T GetData<T>() where T : Component
    {
        // 從子物件開始搜尋，排除根物件本身；包含停用的子物件。
        foreach (Transform child in transform)
        {
            T data = child.GetComponentInChildren<T>(true);
            if (data != null)
            {
                return data;
            }
        }

        Debug.LogWarning($"GameData 的子階層中找不到 {typeof(T).Name}，請確認 Prefab 配置。", this);
        return null;
    }

    private void OnDestroy()
    {
        // 重複副本的銷毀不能清掉真正存活的實例。
        if (instance == this)
        {
            instance = null;
        }
    }
}
