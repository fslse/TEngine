#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// ZMWorld 编辑器工具的独立设计系统。
/// 与 ZMAsset 共享视觉规范，但不建立 Editor 程序集依赖。
/// </summary>
internal static class ZMWorldEditorStyles
{
    internal static readonly Color Window = new Color32(25, 28, 33, 255);
    internal static readonly Color Header = new Color32(22, 25, 29, 255);
    internal static readonly Color Sidebar = new Color32(24, 27, 32, 255);
    internal static readonly Color Panel = new Color32(34, 38, 44, 255);
    internal static readonly Color Border = new Color32(58, 64, 73, 255);
    internal static readonly Color Accent = new Color32(53, 135, 235, 255);
    internal static readonly Color Muted = new Color32(145, 154, 166, 255);

    internal static GUIStyle Card;
    internal static GUIStyle CardSelected;
    internal static GUIStyle FieldBox;
    internal static GUIStyle Input;
    internal static GUIStyle Search;
    internal static GUIStyle PrimaryButton;
    internal static GUIStyle SecondaryButton;
    internal static GUIStyle IconButton;
    internal static GUIStyle DeleteButton;
    internal static GUIStyle Navigation;
    internal static GUIStyle NavigationSelected;
    internal static GUIStyle NavigationText;
    internal static GUIStyle NavigationTextSelected;
    internal static GUIStyle ToggleOff;
    internal static GUIStyle ToggleOn;
    internal static GUIStyle Title;
    internal static GUIStyle PageTitle;
    internal static GUIStyle SectionTitle;
    internal static GUIStyle Body;
    internal static GUIStyle Hint;
    internal static GUIStyle Badge;
    internal static GUIStyle CodeArea;

    private static Texture2D _windowTexture;
    private static Texture2D _headerTexture;

    internal static void Ensure()
    {
        if (Card != null) return;

        _windowTexture = Solid(Window);
        _headerTexture = Solid(Header);
        Card = Box(Rounded(32, 9, Panel, Border, 1), 9, new RectOffset(18, 18, 16, 16));
        CardSelected = Box(Rounded(32, 9, new Color32(37, 54, 73, 255),
            new Color32(54, 141, 239, 255), 1), 9, new RectOffset(18, 18, 16, 16));
        FieldBox = Box(Rounded(24, 6, new Color32(20, 22, 26, 255), Border, 1),
            7, new RectOffset());
        Input = new GUIStyle(GUIStyle.none)
        {
            normal = { background = null, textColor = Color.white },
            focused = { background = null, textColor = Color.white },
            hover = { background = null, textColor = Color.white },
            active = { background = null, textColor = Color.white },
            border = new RectOffset(),
            padding = new RectOffset(12, 12, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            fontSize = 12,
            fixedHeight = 34
        };
        Search = new GUIStyle(Input) { padding = new RectOffset(34, 12, 0, 0) };
        PrimaryButton = Button(Rounded(28, 8, Accent, Accent, 0),
            Rounded(28, 8, new Color32(66, 151, 246, 255), Accent, 0), Color.white);
        SecondaryButton = Button(Rounded(28, 8, new Color32(40, 44, 51, 255), Border, 1),
            Rounded(28, 8, new Color32(48, 53, 61, 255), new Color32(78, 87, 99, 255), 1),
            new Color32(222, 227, 234, 255));
        IconButton = new GUIStyle(SecondaryButton) { padding = new RectOffset(), fixedWidth = 34 };
        DeleteButton = new GUIStyle(SecondaryButton)
        {
            padding = new RectOffset(), fixedWidth = 34,
            normal = { textColor = new Color32(224, 128, 132, 255) }
        };
        Navigation = new GUIStyle(GUIStyle.none)
        {
            fixedHeight = 48, fontSize = 13, alignment = TextAnchor.MiddleLeft,
            border = new RectOffset(8, 8, 8, 8),
            padding = new RectOffset(48, 12, 0, 0),
            normal = { textColor = new Color32(166, 175, 187, 255) },
            hover = { background = Rounded(28, 7, new Color32(32, 37, 44, 255), Border, 0), textColor = Color.white }
        };
        NavigationSelected = new GUIStyle(Navigation)
        {
            normal = { background = Rounded(24, 7, new Color32(35, 49, 66, 255), Border, 0), textColor = new Color32(94, 169, 249, 255) },
            hover = { background = Rounded(24, 7, new Color32(39, 55, 74, 255), Border, 0), textColor = Color.white },
            active = { background = Rounded(24, 7, new Color32(32, 47, 64, 255), Border, 0), textColor = Color.white }
        };
        NavigationText = new GUIStyle(Navigation)
        {
            normal = { background = null, textColor = new Color32(166, 175, 187, 255) },
            hover = { background = null, textColor = new Color32(202, 210, 220, 255) },
            active = { background = null, textColor = Color.white }
        };
        NavigationTextSelected = new GUIStyle(NavigationText)
        {
            normal = { background = null, textColor = new Color32(94, 169, 249, 255) },
            hover = { background = null, textColor = new Color32(112, 183, 255, 255) }
        };
        ToggleOff = Box(Rounded(24, 7, new Color32(38, 42, 48, 255), Border, 1), 7, new RectOffset());
        ToggleOn = Box(Rounded(24, 7, new Color32(42, 75, 108, 255), Accent, 1), 7, new RectOffset());
        Title = Label(22, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        PageTitle = Label(25, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        SectionTitle = Label(16, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        Body = Label(12, FontStyle.Normal, new Color32(218, 224, 232, 255), TextAnchor.MiddleLeft);
        Hint = Label(11, FontStyle.Normal, Muted, TextAnchor.MiddleLeft);
        Badge = Box(Rounded(24, 7, new Color32(31, 35, 41, 255), Border, 1), 7,
            new RectOffset(10, 10, 5, 5));
        CodeArea = new GUIStyle(Input)
        {
            fixedHeight = 0, alignment = TextAnchor.UpperLeft, wordWrap = false,
            padding = new RectOffset(12, 12, 10, 10), font = EditorGUIUtility.Load("Fonts/RobotoMono/RobotoMono-Regular.ttf") as Font
        };
    }

    internal static Texture2D WindowTexture => _windowTexture;
    internal static Texture2D HeaderTexture => _headerTexture;

    internal static string TextField(Rect rect, string value)
    {
        GUI.Box(rect, GUIContent.none, FieldBox);
        return GUI.TextField(rect, value ?? string.Empty, Input);
    }

    internal static bool Toggle(Rect rect, bool value)
    {
        GUI.Box(rect, GUIContent.none, value ? ToggleOn : ToggleOff);
        Rect mark = new Rect(rect.x + 8, rect.y + 8, rect.width - 16, rect.height - 16);
        if (value) EditorGUI.DrawRect(mark, Accent);
        if (GUI.Button(rect, GUIContent.none, GUIStyle.none)) value = !value;
        return value;
    }

    private static GUIStyle Button(Texture2D normal, Texture2D hover, Color text)
    {
        return new GUIStyle(GUIStyle.none)
        {
            fixedHeight = 34, alignment = TextAnchor.MiddleCenter, fontSize = 13,
            border = new RectOffset(7, 7, 7, 7),
            fontStyle = FontStyle.Bold, padding = new RectOffset(12, 12, 0, 0),
            normal = { background = normal, textColor = text },
            hover = { background = hover, textColor = Color.white },
            active = { background = normal, textColor = Color.white },
            focused = { background = normal, textColor = text }
        };
    }

    private static GUIStyle Label(int size, FontStyle fontStyle, Color color, TextAnchor anchor)
    {
        return new GUIStyle(EditorStyles.label)
        {
            fontSize = size, fontStyle = fontStyle, alignment = anchor,
            normal = { textColor = color }
        };
    }

    private static GUIStyle Box(Texture2D texture, int radius, RectOffset padding)
    {
        return new GUIStyle(GUIStyle.none)
        {
            normal = { background = texture },
            border = new RectOffset(radius, radius, radius, radius),
            padding = padding
        };
    }

    private static Texture2D Solid(Color color)
    {
        var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private static Texture2D Rounded(int size, int radius, Color fill, Color border, int borderWidth)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        float centerMin = radius - 0.5f;
        float centerMax = size - radius - 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float nearestX = Mathf.Clamp(x, centerMin, centerMax);
            float nearestY = Mathf.Clamp(y, centerMin, centerMax);
            float distance = Vector2.Distance(new Vector2(x, y), new Vector2(nearestX, nearestY));
            float outer = Mathf.Clamp01(radius + 0.5f - distance);
            float inner = borderWidth <= 0 ? outer : Mathf.Clamp01(radius - borderWidth + 0.5f - distance);
            Color color = Color.Lerp(border, fill, inner);
            color.a *= outer;
            pixels[y * size + x] = color;
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }
}
#endif
