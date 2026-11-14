using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 放在獨立根物件，轉場與黑幕跨場景保留，不隨單輪 GameUI 銷毀。
/// 轉場期間同時使用黑幕與 IsTransitioning 阻擋玩家輸入。
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-1100)]
public class SceneTransitionController : MonoBehaviour
{
    private static SceneTransitionController instance;

    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.5f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.5f;

    public bool IsTransitioning { get; private set; }

    private Coroutine transitionRoutine;
    private readonly Dictionary<EventSystem, bool> navigationStates = new Dictionary<EventSystem, bool>();

    public static SceneTransitionController Instance
    {
        get
        {
            // 僅被動搜尋；需要建立時由場景入口使用 Inspector 指定的 Prefab。
            if (instance == null)
            {
                instance = FindAnyObjectByType<SceneTransitionController>();
            }

            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        instance = null;
    }

    private void Awake()
    {
        if (transform.parent != null)
        {
            Debug.LogError("SceneTransitionController 必須放在獨立根物件，不可再放在 GameUI 子階層。", this);
            enabled = false;
            return;
        }

        if (instance != null && instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        instance = this;
        ResetTransition();
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void LoadScene(string sceneName)
    {
        BeginTransition(sceneName, false);
    }

    public void LoadSceneAndEndGame(string sceneName)
    {
        BeginTransition(sceneName, true);
    }

    private void BeginTransition(string sceneName, bool endCurrentGame)
    {
        if (!isActiveAndEnabled || IsTransitioning)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"無法載入場景「{sceneName}」，請確認名稱及 Build Settings。", this);
            return;
        }

        Image image = fadeOverlay != null ? fadeOverlay.GetComponent<Image>() : null;
        Canvas canvas = fadeOverlay != null ? fadeOverlay.GetComponentInParent<Canvas>() : null;
        if (transform.parent != null || fadeOverlay == null || !fadeOverlay.transform.IsChildOf(transform) ||
            !fadeOverlay.gameObject.activeInHierarchy ||
            image == null || !image.isActiveAndEnabled || !image.raycastTarget ||
            canvas == null || !canvas.isActiveAndEnabled ||
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            Debug.LogError("請在獨立轉場根物件下配置保持啟用的 Overlay Canvas、黑色 Image 與 CanvasGroup；Image 須開啟 Raycast Target。", this);
            return;
        }

        // 先上鎖，取消拖曳的同步回呼也不能再次開始轉場。
        IsTransitioning = true;
        fadeOverlay.blocksRaycasts = true;
        transitionRoutine = StartCoroutine(Transition(sceneName, endCurrentGame));
    }

    private IEnumerator Transition(string sceneName, bool endCurrentGame)
    {
        try
        {
            LockNavigation();
            CancelInteractions();
            yield return Fade(1f, fadeOutDuration);
            // 即使淡出時間是零，也先讓全黑畫面有一幀可呈現。
            yield return null;

            if (endCurrentGame)
            {
                yield return EndCurrentGame();
            }

            AsyncOperation operation = null;
            try
            {
                operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            }
            catch (Exception exception)
            {
                // 載入無法啟動時仍淡回原場景，不把玩家留在黑幕中。
                Debug.LogException(exception, this);
            }

            if (operation != null)
            {
                while (!operation.isDone)
                {
                    yield return null;
                }
            }
            else
            {
                Debug.LogError($"場景「{sceneName}」未能開始載入。", this);
            }

            yield return Fade(0f, fadeInDuration);
        }
        finally
        {
            ResetTransition();
        }
    }

    private IEnumerator Fade(float targetAlpha, float duration)
    {
        if (fadeOverlay == null)
        {
            yield break;
        }

        float startAlpha = fadeOverlay.alpha;
        float elapsed = 0f;
        while (fadeOverlay != null && elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = targetAlpha;
        }
    }

    private void CancelInteractions()
    {
        GameUI owner = GameUI.Instance;
        if (owner == null)
        {
            return;
        }

        if (owner.CardDragController != null)
        {
            owner.CardDragController.CancelDrag();
        }

        foreach (CardView view in owner.GetComponentsInChildren<CardView>(true))
        {
            view.CancelDragGesture();
        }

        foreach (ScrollRect scroll in owner.GetComponentsInChildren<ScrollRect>(true))
        {
            // 停止已捕捉指標的捲動，黑幕只會阻止新的指標命中。
            if (EventSystem.current != null)
            {
                scroll.OnEndDrag(new PointerEventData(EventSystem.current));
            }

            scroll.StopMovement();
        }
    }

    private IEnumerator EndCurrentGame()
    {
        // 保存舊參照，不在等待期間反覆搜尋 Instance，避免綁到銷毀交接中的物件。
        GameUI oldUI = GameUI.Instance;
        GameData oldData = GameData.Instance;
        if (oldUI != null)
        {
            // 先讓 UI 解除事件、取消效果，背包此時仍存在，供原有收尾使用。
            oldUI.gameObject.SetActive(false);
            Destroy(oldUI.gameObject);
        }

        if (oldData != null)
        {
            oldData.gameObject.SetActive(false);
            Destroy(oldData.gameObject);
        }

        // Destroy 延至本幀結束；舊 OnDestroy 清空 Instance 後，才能讓新 Lobby Awake。
        do
        {
            yield return null;
        }
        while (oldUI != null || oldData != null);
    }

    private void Update()
    {
        if (IsTransitioning)
        {
            LockNavigation();
        }
    }

    private void LockNavigation()
    {
        // 新場景會建立新的 EventSystem，同樣需暫停 Submit／導航事件。
        foreach (EventSystem system in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
        {
            if (!navigationStates.ContainsKey(system))
            {
                navigationStates.Add(system, system.sendNavigationEvents);
            }

            system.sendNavigationEvents = false;
            if (system.currentSelectedGameObject != null)
            {
                system.SetSelectedGameObject(null);
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsTransitioning)
        {
            LockNavigation();
        }
    }

    private void ResetTransition()
    {
        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
            fadeOverlay.interactable = false;
        }

        foreach (KeyValuePair<EventSystem, bool> state in navigationStates)
        {
            if (state.Key != null)
            {
                state.Key.sendNavigationEvents = state.Value;
            }
        }

        navigationStates.Clear();
        IsTransitioning = false;
        transitionRoutine = null;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
        }

        // 已開始的 LoadSceneAsync 無法取消；獨立轉場物件必須保持啟用。
        ResetTransition();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
