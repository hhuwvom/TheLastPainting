using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Ending 場景入口：隱藏遊戲操作 UI，等待既有轉場淡入完成後開始結局。
/// 不建立或銷毀 GameUI／GameData。
/// </summary>
[DisallowMultipleComponent]
public class Ending : MonoBehaviour
{
    [SerializeField] private CanvasGroup darkOverlay;
    [SerializeField] private TextMeshProUGUI endingText;
    [SerializeField] private CanvasGroup endingTextCanvasGroup;
    [SerializeField] private CanvasGroup endingPanel;

    [SerializeField, Min(0f)] private float paintingHoldDuration = 3f;
    [SerializeField, Min(0f)] private float fadeInDuration = 1.5f;
    [SerializeField, Min(0f)] private float textHoldDuration = 3f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 1f;
    [SerializeField, Range(0f, 1f)] private float overlayAlpha = 0.6f;
    [SerializeField, TextArea(2, 4)] private string[] endingMessages =
    {
        "有些回憶，會隨著時間逐漸褪色。",
        "但那一天的陽光，終於被永遠留了下來。"
    };

    private SceneTransitionController transition;
    private bool endingStarted;

    private void Awake()
    {
        InitializeGroup(darkOverlay);
        InitializeGroup(endingTextCanvasGroup);
        InitializeGroup(endingPanel);
        if (endingText != null)
        {
            endingText.text = string.Empty;
            endingText.raycastTarget = false;
        }

        GameUI gameUI = GameUI.Instance;
        if (gameUI != null)
        {
            gameUI.HideGameplayUI();
        }

        transition = SceneTransitionController.Instance;
    }

    private IEnumerator Start()
    {
        if (transition != null && transition.IsTransitioning)
        {
            // 等實際狀態，不用固定秒數；元件不存在時也能獨立測試此場景。
            yield return new WaitUntil(() => transition == null || !transition.IsTransitioning);
        }

        PlayEnding();
    }

    private void PlayEnding()
    {
        if (endingStarted)
        {
            return;
        }

        if (darkOverlay == null || endingText == null || endingTextCanvasGroup == null || endingPanel == null)
        {
            Debug.LogError("請先指定 Ending 的 Dark Overlay、Ending Text、Ending Text Canvas Group 與 Ending Panel。", this);
            return;
        }

        endingStarted = true;
        Debug.Log("Ending started.");
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // 既有場景轉場已淡入完整畫作，先保留欣賞時間，不再淡化 Painting。
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, paintingHoldDuration));
        yield return Fade(darkOverlay, Mathf.Clamp01(overlayAlpha), fadeInDuration);

        if (endingMessages != null)
        {
            foreach (string message in endingMessages)
            {
                if (string.IsNullOrWhiteSpace(message))
                {
                    continue;
                }

                endingText.text = message;
                yield return Fade(endingTextCanvasGroup, 1f, fadeInDuration);
                yield return new WaitForSecondsRealtime(Mathf.Max(0f, textHoldDuration));
                yield return Fade(endingTextCanvasGroup, 0f, fadeOutDuration);
            }
        }

        endingText.text = string.Empty;
        yield return Fade(endingPanel, 1f, fadeInDuration);
        // 完全顯示後才開放按鈕及 Raycast，重新開始由 SceneTransitionTrigger 接線。
        endingPanel.interactable = true;
        endingPanel.blocksRaycasts = true;
    }

    private IEnumerator Fade(CanvasGroup group, float targetAlpha, float duration)
    {
        if (duration <= 0f)
        {
            group.alpha = targetAlpha;
            yield break;
        }

        float startAlpha = group.alpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        group.alpha = targetAlpha;
    }

    private void InitializeGroup(CanvasGroup group)
    {
        if (group != null)
        {
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
    }
}
