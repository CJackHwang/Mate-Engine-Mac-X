using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollHelper : MonoBehaviour, IScrollHandler, IBeginDragHandler
{
    [Tooltip("每帧完成的滚动比例（按每秒 60 帧计算），0 表示立即滚动")]
    [Range(0f, 1f)] public float smoothFactor = 0.1f;
    public float pixelsPerNotch = 80f;
    public float inputMultiplier = 1f;

    private ScrollRect scrollRect;
    private TMP_Dropdown[] dropdowns;
    private float originalSensitivity;
    private float remaining;

    void OnEnable()
    {
        scrollRect = GetComponent<ScrollRect>();
        dropdowns = GetComponentsInChildren<TMP_Dropdown>(true);
        // 同一对象的两个滚动处理器都会收到事件，只让本组件计算滚轮位移。
        originalSensitivity = scrollRect.scrollSensitivity;
        scrollRect.scrollSensitivity = 0;
    }

    void OnDisable()
    {
        remaining = 0;
        if (scrollRect) scrollRect.scrollSensitivity = originalSensitivity;
    }

    private bool PopupOpen()
    {
        foreach (var dropdown in dropdowns)
            if (dropdown && dropdown.IsExpanded) return true;
        return false;
    }

    public void OnBeginDrag(PointerEventData data) => remaining = 0;

    public void OnScroll(PointerEventData data)
    {
        if (scrollRect.isActiveAndEnabled && scrollRect.vertical && !PopupOpen())
            remaining += data.scrollDelta.y * pixelsPerNotch * inputMultiplier;
    }

    void LateUpdate()
    {
        if (remaining == 0 && scrollRect.velocity == Vector2.zero) return;
        if (PopupOpen() || !scrollRect.isActiveAndEnabled || !scrollRect.content)
        {
            remaining = 0;
            scrollRect.StopMovement();
            return;
        }
        if (remaining == 0) return;
        var viewport = scrollRect.viewport ? scrollRect.viewport : (RectTransform)transform;
        float range = scrollRect.content.rect.height - viewport.rect.height;
        if (range <= 0)
        {
            remaining = 0;
            return;
        }
        float fraction = smoothFactor <= 0 ? 1 : 1 - Mathf.Pow(1 - smoothFactor, Time.unscaledDeltaTime * 60);
        float position = scrollRect.verticalNormalizedPosition + remaining * fraction / range;
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(position);
        remaining *= 1 - fraction;
        if (position <= 0 || position >= 1 || Mathf.Abs(remaining) < .01f) remaining = 0;
    }
}
