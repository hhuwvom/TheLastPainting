using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 顯示單一簡短提示；新訊息取代舊訊息，不阻擋遊戲操作。
/// 保持物件啟用，以文字透明度控制顯隱。
/// </summary>
[DisallowMultipleComponent]
public class HintMessageController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.2f;
    [SerializeField, Min(0f)] private float displayDuration = 2f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.3f;

    private Coroutine displayRoutine;

    private void Awake()
    {
        if (messageText != null)
        {
            messageText.raycastTarget = false;
        }

        Hide();
    }

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        Hide();
    }

    public void Show(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Hide();
            return;
        }

        if (messageText == null)
        {
            Debug.LogError("請先指定 HintMessage 的 Message Text。", this);
            return;
        }

        if (!isActiveAndEnabled)
        {
            Debug.LogWarning("HintMessageController 必須保持啟用才能顯示提示。", this);
            return;
        }

        // 先停止唯一的舊動畫，避免舊 Coroutine 再改寫新訊息的透明度。
        Hide();
        messageText.raycastTarget = false;
        messageText.text = message;
        displayRoutine = StartCoroutine(DisplayMessage());
    }

    public void Hide()
    {
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        if (messageText != null)
        {
            messageText.alpha = 0f;
            messageText.text = string.Empty;
        }
    }

    private IEnumerator DisplayMessage()
    {
        yield return Fade(0f, 1f, fadeInDuration);

        float remaining = Mathf.Max(0f, displayDuration);
        while (remaining > 0f && messageText != null)
        {
            remaining -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return Fade(1f, 0f, fadeOutDuration);
        if (messageText != null)
        {
            messageText.text = string.Empty;
        }

        displayRoutine = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration && messageText != null)
        {
            elapsed += Time.unscaledDeltaTime;
            messageText.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        // duration 為 0 或負數時直接完成，不做除法。
        if (messageText != null)
        {
            messageText.alpha = to;
        }
    }

    private void OnActiveSceneChanged(Scene previous, Scene next)
    {
        Hide();
    }
}
