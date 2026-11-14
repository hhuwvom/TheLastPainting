using UnityEngine;

/// <summary>
/// 共用 UI 根物件，管理唯一實例並快取自身子階層的 UI 控制元件。
/// 請掛在場景根物件上。
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-900)]
public class GameUI : MonoBehaviour
{
    private static GameUI instance;

    public DialoguePanelController DialoguePanelController { get; private set; }
    public CardInventoryPanel CardInventoryPanel { get; private set; }
    public CardCollectionEffect CardCollectionEffect { get; private set; }
    public CardDragController CardDragController { get; private set; }
    public HintMessageController HintMessageController { get; private set; }

    public static GameUI Instance
    {
        get
        {
            // 未登記或原實例已銷毀時，才被動搜尋；不自動建立物件。
            if (instance == null)
            {
                instance = FindAnyObjectByType<GameUI>();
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

        DialoguePanelController = GetData<DialoguePanelController>();
        CardInventoryPanel = GetData<CardInventoryPanel>();
        CardCollectionEffect = GetData<CardCollectionEffect>();
        CardDragController = GetData<CardDragController>();
        HintMessageController = GetData<HintMessageController>();

        DontDestroyOnLoad(gameObject);
    }

    public void HideGameplayUI()
    {
        // 先清理互動與殘留內容，再停用各 UI 分支，不銷毀共用資料或根物件。
        if (CardDragController != null)
        {
            CardDragController.CancelDrag();
        }

        if (DialoguePanelController != null)
        {
            DialoguePanelController.Hide();
        }

        if (HintMessageController != null)
        {
            HintMessageController.Hide();
        }

        foreach (Transform child in transform)
        {
            // 轉場已是獨立根物件，旗下只保留本輪遊戲 UI，可全部停用。
            child.gameObject.SetActive(false);
        }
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

        Debug.LogWarning($"GameUI 的子階層中找不到 {typeof(T).Name}，請確認 Prefab 配置。", this);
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
