using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Shared look for every in-scene UI (same palette and sprites as the main menu). Editor-only helpers.
public static class UITheme
{
    public static readonly Color PanelBg = Hex("#0B111C", 0.92f);
    public static readonly Color Accent = Hex("#22D3EE");
    public static readonly Color Success = Hex("#22C55E");
    public static readonly Color Warning = Hex("#F59E0B");
    public static readonly Color Danger = Hex("#EF4444");
    public static readonly Color Neutral = Hex("#1E3A5F");
    public static readonly Color TextMain = Color.white;
    public static readonly Color TextMuted = Hex("#A7B4C6");
    public static readonly Color TextOnLight = Hex("#061018");

    static Sprite fill, border;
    static TMP_FontAsset bold, regular;
    public static Sprite Fill => fill ? fill : fill = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Grok/rounded_fill.png");
    public static Sprite Border => border ? border : border = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Grok/rounded_border.png");
    public static TMP_FontAsset Bold => bold ? bold : bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/Roboto-Bold SDF.asset");
    public static TMP_FontAsset Regular => regular ? regular : regular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/Roboto-Regular SDF.asset");
    public static Sprite Icon(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Grok/Icons/icon_" + name + ".png");

    public static Color Hex(string h, float a = 1f)
    {
        ColorUtility.TryParseHtmlString(h, out var c);
        c.a = a;
        return c;
    }

    // Rounded corners scaled to the element so tiny world-space buttons and 1000-unit panels look alike.
    static void Rounded(Image img, Sprite s)
    {
        img.sprite = s;
        img.type = Image.Type.Sliced;
        var size = ((RectTransform)img.transform).rect.size;
        float side = Mathf.Max(0.0001f, Mathf.Min(size.x, size.y));
        img.pixelsPerUnitMultiplier = Mathf.Max(0.5f, 40f / (side * 0.12f));
    }

    public static void Panel(Image img, bool withBorder = true)
    {
        Undo.RecordObject(img, "UI theme");
        Rounded(img, Fill);
        img.color = PanelBg;
        if (!withBorder || img.transform.Find("ThemeBorder")) return;
        var go = new GameObject("ThemeBorder", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(go, "UI theme");
        go.layer = img.gameObject.layer;
        var rt = (RectTransform)go.transform;
        rt.SetParent(img.transform, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        var b = go.GetComponent<Image>();
        Rounded(b, Border);
        b.pixelsPerUnitMultiplier = img.pixelsPerUnitMultiplier;
        b.color = Hex("#22D3EE", 0.35f);
        b.raycastTarget = false;
    }

    public static void Button(Selectable s, Color c)
    {
        var img = s.targetGraphic as Image;
        if (img != null)
        {
            Undo.RecordObject(img, "UI theme");
            Rounded(img, Fill);
            img.color = Color.white; // the button tint carries the colour
        }
        Undo.RecordObject(s, "UI theme");
        var cb = s.colors;
        cb.normalColor = c;
        cb.selectedColor = c;
        cb.highlightedColor = Color.Lerp(c, Color.white, 0.25f);
        cb.pressedColor = Color.Lerp(c, Color.black, 0.25f);
        cb.disabledColor = Color.Lerp(c, Hex("#334155"), 0.7f);
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.1f;
        s.colors = cb;
        bool light = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f > 0.55f;
        foreach (var t in s.GetComponentsInChildren<TMP_Text>(true))
            Text(t, true, light ? TextOnLight : TextMain);
    }

    public static void Text(TMP_Text t, bool isBold, Color? color = null)
    {
        Undo.RecordObject(t, "UI theme");
        t.font = isBold ? Bold : Regular;
        t.fontSharedMaterial = t.font.material;
        t.fontStyle &= ~FontStyles.Bold;
        if (color.HasValue) t.color = color.Value;
    }
}
