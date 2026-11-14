using UnityEngine;

/// <summary>
/// 保存此入口的目標場景，由 UnityEvent 呼叫；不依賴單輪遊戲的 GameUI。
/// </summary>
[DisallowMultipleComponent]
public class SceneTransitionTrigger : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private bool endCurrentGame;

    public void Load()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        SceneTransitionController transition = SceneTransitionController.Instance;
        if (transition == null)
        {
            Debug.LogError("找不到 SceneTransitionController，請在場景中放置獨立的轉場物件。", this);
            return;
        }

        if (!transition.isActiveAndEnabled)
        {
            Debug.LogError("SceneTransitionController 無法使用，請確認獨立根物件與啟用狀態。", this);
            return;
        }

        if (endCurrentGame)
        {
            transition.LoadSceneAndEndGame(sceneName);
        }
        else
        {
            transition.LoadScene(sceneName);
        }
    }
}
