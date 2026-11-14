using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class ClickableObject : MonoBehaviour
{
    [SerializeField] private UnityEvent onClick = new UnityEvent();

    private MonoBehaviour[] handlers;

    private void Awake()
    {
        // 只快取同一個物件，不搜尋父物件或子物件。
        var foundHandlers = new List<MonoBehaviour>();
        foreach (MonoBehaviour component in GetComponents<MonoBehaviour>())
        {
            if (component is IClickableEventHandler)
            {
                foundHandlers.Add(component);
            }
        }

        handlers = foundHandlers.ToArray();
    }

    public void Click()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        // 保留元件參照，才能檢查 Unity 的銷毀狀態與啟用狀態。
        foreach (MonoBehaviour handler in handlers)
        {
            if (handler != null && handler.isActiveAndEnabled)
            {
                ((IClickableEventHandler)handler).OnClick();
            }
        }

        // Interface 行為全部呼叫完畢後，才派發 Inspector 事件。
        onClick.Invoke();
    }
}
