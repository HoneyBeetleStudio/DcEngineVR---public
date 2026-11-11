using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Hover feedback for world-space menu cards/buttons: grows slightly and lights up the border.
public class MenuCardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Graphic border;
    public float hoverScale = 1.04f;
    public float idleBorderAlpha = 0.25f;

    bool hovered;
    Vector3 baseScale;

    void Awake() => baseScale = transform.localScale;

    void OnDisable()
    {
        hovered = false;
        transform.localScale = baseScale;
        SetBorderAlpha(idleBorderAlpha);
    }

    public void OnPointerEnter(PointerEventData _) => hovered = true;
    public void OnPointerExit(PointerEventData _) => hovered = false;

    void Update()
    {
        float t = 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * (hovered ? hoverScale : 1f), t);
        if (border != null)
            SetBorderAlpha(Mathf.Lerp(border.color.a, hovered ? 1f : idleBorderAlpha, t));
    }

    void SetBorderAlpha(float a)
    {
        if (border == null) return;
        var c = border.color;
        c.a = a;
        border.color = c;
    }
}
