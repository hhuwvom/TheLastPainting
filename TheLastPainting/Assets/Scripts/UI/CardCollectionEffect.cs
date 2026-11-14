using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 在共用 UI 上播放收集效果，集中管理來源點擊鎖與暫時卡面。
/// 不新增或移除背包資料，也不改變卡牌欄的展開狀態。
/// </summary>
[DisallowMultipleComponent]
public class CardCollectionEffect : MonoBehaviour
{
    [SerializeField] private CardView cardViewPrefab;
    [SerializeField] private RectTransform effectsRoot;
    [SerializeField] private RectTransform collectionDestination;
    [SerializeField] private GameObject interactionBlocker;
    [SerializeField] private Camera sceneCamera;
    [SerializeField, Min(0.01f)] private float duration = 0.6f;
    [SerializeField, Min(0f)] private float startScale = 0.55f;
    [SerializeField, Min(0f)] private float endScale = 0.1f;
    [SerializeField] private AnimationCurve easing = new AnimationCurve(
        new Keyframe(0f, 0f, 2f, 2f), new Keyframe(1f, 1f, 0f, 0f));

    // 每次動畫有自己的狀態；不同物品不共用同一張暫時卡面。
    private class Playback
    {
        public ClickableObject Source;
        public Scene SourceScene;
        public bool SourceWasEnabled;
        public bool ExpectHidden;
        public CardInventory Inventory;
        public CardView View;
        public RectTransform Rect;
        public Coroutine Routine;
        public Action<bool> OnFinished;
        public bool Finished;
    }

    private readonly List<Playback> playbacks = new List<Playback>();

    public bool IsPlaying => playbacks.Count > 0;

    private void Awake()
    {
        UpdateInteractionBlocker();
    }

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        UpdateInteractionBlocker();
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        CancelAll(true);
        UpdateInteractionBlocker();
    }

    private void UpdateInteractionBlocker()
    {
        if (interactionBlocker != null)
        {
            // 所有動畫共用遮擋區，最後一個完成或取消後才關閉。
            interactionBlocker.SetActive(isActiveAndEnabled && playbacks.Count > 0);
        }
    }

    /// <summary>
    /// 成功啟動就立即鎖定來源，之後完成或取消均通知一次。
    /// 回傳 false 表示沒有啟動，不呼叫完成通知，來源維持原狀。
    /// </summary>
    public bool TryPlay(ClickableObject source, CardData cardData, Vector3 worldPosition,
        bool hideAfterCollect, Action<bool> onFinished)
    {
        if (source == null || !source.enabled || cardData == null)
        {
            return false;
        }

        foreach (Playback running in playbacks)
        {
            if (running.Source == source)
            {
                return false;
            }
        }

        bool wasEnabled = source.enabled;
        source.enabled = false;

        Camera worldCamera = sceneCamera != null ? sceneCamera : Camera.main;
        if (!isActiveAndEnabled || cardViewPrefab == null || effectsRoot == null ||
            !effectsRoot.gameObject.activeInHierarchy || collectionDestination == null ||
            worldCamera == null || !(cardViewPrefab.transform is RectTransform) ||
            !TryGetCanvasCamera(effectsRoot, out Camera uiCamera))
        {
            source.enabled = wasEnabled;
            Debug.LogWarning("無法播放收集效果，請確認效果元件、Prefab、UI 根節點、收納點與攝影機。", this);
            return false;
        }

        Vector3 screenPosition = worldCamera.WorldToScreenPoint(worldPosition);
        if (screenPosition.z <= 0f ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                effectsRoot, screenPosition, uiCamera, out Vector2 startPosition) ||
            !TryGetDestination(out _))
        {
            source.enabled = wasEnabled;
            Debug.LogWarning("收集效果的起點或收納點無法轉換到 UI 座標。", this);
            return false;
        }

        GameData gameData = GameData.Instance;
        var playback = new Playback
        {
            Source = source,
            SourceScene = source.gameObject.scene,
            SourceWasEnabled = wasEnabled,
            ExpectHidden = hideAfterCollect,
            Inventory = gameData != null ? gameData.CardInventory : null,
            OnFinished = onFinished
        };

        try
        {
            playback.View = Instantiate(cardViewPrefab, effectsRoot, false);
            playback.Rect = (RectTransform)playback.View.transform;
            playback.View.SetData(cardData);
            foreach (Graphic graphic in playback.View.GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }

            // 不受父層錨點差異影響，以 EffectsRoot 的局部座標移動。
            playback.Rect.anchorMin = effectsRoot.pivot;
            playback.Rect.anchorMax = effectsRoot.pivot;
            playback.Rect.pivot = new Vector2(0.5f, 0.5f);
            playback.Rect.localRotation = Quaternion.identity;
            playback.Rect.localPosition = startPosition;
            Vector3 baseScale = playback.Rect.localScale;
            playback.Rect.localScale = baseScale * startScale;
            playback.View.gameObject.SetActive(true);

            // Blocker 只能擋新操作；已經開始的抓牌需主動取消。
            GameUI gameUI = GameUI.Instance;
            if (gameUI != null && gameUI.CardDragController != null)
            {
                gameUI.CardDragController.CancelDrag();
            }

            playbacks.Add(playback);
            UpdateInteractionBlocker();
            playback.Routine = StartCoroutine(Animate(playback, startPosition, baseScale));
            return true;
        }
        catch (Exception exception)
        {
            // 尚未成功啟動時不呼叫完成通知，交由呼叫端走失敗收尾。
            playback.OnFinished = null;
            playback.Inventory = null;
            Finish(playback, false, true);
            Debug.LogException(exception, this);
            return false;
        }
    }

    private IEnumerator Animate(Playback playback, Vector2 startPosition, Vector3 baseScale)
    {
        // 先讓收集呼叫完成資料加入與隱藏，再開始逐幀移動。
        yield return null;

        float elapsed = 0f;
        float animationDuration = Mathf.Max(0.01f, duration);
        while (elapsed < animationDuration)
        {
            if (!CanContinue(playback) || !TryGetDestination(out Vector2 destination))
            {
                Finish(playback, false, true);
                yield break;
            }

            float t = elapsed / animationDuration;
            float eased = easing != null ? Mathf.Clamp01(easing.Evaluate(t)) : 1f - (1f - t) * (1f - t);
            playback.Rect.localPosition = Vector2.Lerp(startPosition, destination, eased);
            playback.Rect.localScale = baseScale * Mathf.Lerp(startScale, endScale, eased);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (CanContinue(playback) && TryGetDestination(out Vector2 finalPosition))
        {
            playback.Rect.localPosition = finalPosition;
            playback.Rect.localScale = baseScale * endScale;
            Finish(playback, true, true);
        }
        else
        {
            Finish(playback, false, true);
        }
    }

    private bool CanContinue(Playback playback)
    {
        return playback.Source != null && playback.SourceScene.isLoaded &&
            playback.Source.gameObject.scene == playback.SourceScene &&
            (playback.ExpectHidden || playback.Source.gameObject.activeInHierarchy) &&
            effectsRoot != null && effectsRoot.gameObject.activeInHierarchy &&
            playback.View != null && playback.View.gameObject.activeInHierarchy;
    }

    private bool TryGetDestination(out Vector2 position)
    {
        position = default;
        if (effectsRoot == null || collectionDestination == null ||
            !TryGetCanvasCamera(effectsRoot, out Camera effectsCamera) ||
            !TryGetCanvasCamera(collectionDestination, out Camera targetCamera))
        {
            return false;
        }

        Vector3 center = collectionDestination.TransformPoint(collectionDestination.rect.center);
        if (targetCamera != null && targetCamera.WorldToScreenPoint(center).z <= 0f)
        {
            return false;
        }

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(targetCamera, center);
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            effectsRoot, screenPosition, effectsCamera, out position);
    }

    private bool TryGetCanvasCamera(RectTransform rect, out Camera camera)
    {
        camera = null;
        Canvas canvas = rect.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return false;
        }

        canvas = canvas.rootCanvas;
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return true;
        }

        camera = canvas.worldCamera;
        return camera != null;
    }

    private void Finish(Playback playback, bool completed, bool restoreSource)
    {
        if (playback.Finished)
        {
            return;
        }

        playback.Finished = true;
        playbacks.Remove(playback);
        UpdateInteractionBlocker();
        if (playback.View != null)
        {
            playback.View.gameObject.SetActive(false);
            Destroy(playback.View.gameObject);
        }

        if (restoreSource && playback.Source != null && playback.SourceScene.isLoaded &&
            playback.Source.gameObject.scene == playback.SourceScene)
        {
            // 只還原元件原狀，絕不啟用來源 GameObject；隱藏的物品仍保持隱藏。
            playback.Source.enabled = playback.SourceWasEnabled;
        }

        Action<bool> onFinished = playback.OnFinished;
        playback.OnFinished = null;
        try
        {
            onFinished?.Invoke(completed);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }

        // 每次動畫收尾後才通知 UI；取消也需呈現已經加入的卡牌。
        CardInventory inventory = playback.Inventory;
        playback.Inventory = null;
        try
        {
            if (inventory != null)
            {
                inventory.NotifyChanged();
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }
    }

    private void Cancel(Playback playback, bool restoreSource)
    {
        if (playback.Routine != null)
        {
            StopCoroutine(playback.Routine);
        }

        Finish(playback, false, restoreSource);
    }

    private void CancelAll(bool restoreSource)
    {
        // 使用快照，完成通知即使變動清單也不影響清理。
        foreach (Playback playback in playbacks.ToArray())
        {
            Cancel(playback, restoreSource);
        }
    }

    private void OnActiveSceneChanged(Scene previous, Scene next)
    {
        // 切場景不再恢復舊場景互動，也不讓共用 UI 留下舊效果。
        CancelAll(false);
    }

    private void OnSceneUnloaded(Scene scene)
    {
        foreach (Playback playback in playbacks.ToArray())
        {
            if (playback.SourceScene == scene)
            {
                Cancel(playback, false);
            }
        }
    }
}
