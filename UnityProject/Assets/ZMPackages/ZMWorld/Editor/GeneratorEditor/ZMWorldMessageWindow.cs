#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// ZMWorld 编辑器工具的统一结果提示窗口。
/// 该窗口只负责结果展示，不依赖具体生成流程，便于其他编辑器功能复用。
/// </summary>
internal sealed class ZMWorldMessageWindow : EditorWindow
{
    private enum MessageMode
    {
        Success,
        Confirmation
    }

    private const float WindowWidth = 460f;
    private const float WindowHeight = 286f;
    private const double FadeDuration = 0.16d;

    private string _title;
    private string _message;
    private string _targetPath;
    private double _openedAt;
    private MessageMode _mode;
    private Action _confirmAction;
    private GUIStyle _pathStyle;

    internal static void ShowSuccess(EditorWindow owner, string title, string message, string targetPath)
    {
        // 生成预览窗口会在请求提示后立即关闭。延迟到下一次编辑器更新再创建，
        // 避免 Popup 被 Unity 作为所属窗口的临时浮层一并销毁。
        Rect ownerPosition = owner != null ? owner.position : default;
        EditorApplication.delayCall += () =>
        {
            var window = CreateInstance<ZMWorldMessageWindow>();
            window._mode = MessageMode.Success;
            window._title = title;
            window._message = message;
            window._targetPath = targetPath;
            window._openedAt = EditorApplication.timeSinceStartup;
            window.position = CenterOverRect(ownerPosition);
            window.ShowPopup();
            window.Focus();
        };
    }

    internal static void ShowOverwriteConfirmation(
        EditorWindow owner, string targetPath, Action confirmAction)
    {
        var window = CreateInstance<ZMWorldMessageWindow>();
        window._mode = MessageMode.Confirmation;
        window._title = "文件已存在";
        window._message = "目标位置已有同名脚本，覆盖后原内容将无法恢复。";
        window._targetPath = targetPath;
        window._confirmAction = confirmAction;
        window._openedAt = EditorApplication.timeSinceStartup;
        window.position = CenterOverRect(owner != null ? owner.position : default);
        window.ShowPopup();
        window.Focus();
    }

    private static Rect CenterOverRect(Rect ownerPosition)
    {
        bool hasOwnerPosition = ownerPosition.width > 0f && ownerPosition.height > 0f;
        Rect anchor = hasOwnerPosition
            ? ownerPosition
            : new Rect(Screen.currentResolution.width * .5f, Screen.currentResolution.height * .5f, 0, 0);
        return new Rect(
            anchor.x + (anchor.width - WindowWidth) * .5f,
            anchor.y + (anchor.height - WindowHeight) * .5f,
            WindowWidth,
            WindowHeight);
    }

    private void OnGUI()
    {
        ZMWorldEditorStyles.Ensure();
        float alpha = Mathf.Clamp01((float)((EditorApplication.timeSinceStartup - _openedAt) / FadeDuration));
        Color previousColor = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alpha);

        Rect bounds = new Rect(1, 1, position.width - 2, position.height - 2);
        GUI.Box(bounds, GUIContent.none, ZMWorldEditorStyles.Card);
        DrawContent(bounds);

        GUI.color = previousColor;
        if (alpha < 1f) Repaint();
    }

    private void DrawContent(Rect bounds)
    {
        EnsureLocalStyles();
        Rect iconBadge = new Rect(bounds.x + 24, bounds.y + 24, 46, 46);
        GUI.Box(iconBadge, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(iconBadge.x + 10, iconBadge.y + 10, 26, 26),
            _mode == MessageMode.Success
                ? ZMWorldEditorIcons.Icon.Success
                : ZMWorldEditorIcons.Icon.Message,
            _mode == MessageMode.Success
                ? new Color32(86, 202, 143, 255)
                : new Color32(241, 174, 78, 255),
            2f);

        GUI.Label(new Rect(iconBadge.xMax + 14, bounds.y + 22, 330, 26),
            string.IsNullOrEmpty(_title) ? "操作完成" : _title, ZMWorldEditorStyles.SectionTitle);
        GUI.Label(new Rect(iconBadge.xMax + 14, bounds.y + 49, 330, 20),
            string.IsNullOrEmpty(_message) ? "操作已成功完成。" : _message, ZMWorldEditorStyles.Hint);

        Rect pathBox = new Rect(bounds.x + 24, bounds.y + 91, bounds.width - 48, 88);
        GUI.Box(pathBox, GUIContent.none, ZMWorldEditorStyles.FieldBox);
        GUI.Label(new Rect(pathBox.x + 12, pathBox.y + 7, pathBox.width - 24, 16),
            "生成位置", ZMWorldEditorStyles.Hint);
        EditorGUI.SelectableLabel(new Rect(pathBox.x + 12, pathBox.y + 26, pathBox.width - 24, 54),
            string.IsNullOrEmpty(_targetPath) ? "未提供路径" : _targetPath, _pathStyle);

        EditorGUI.DrawRect(new Rect(bounds.x + 24, bounds.yMax - 76, bounds.width - 48, 1),
            ZMWorldEditorStyles.Border);
        if (_mode == MessageMode.Confirmation)
            DrawConfirmationActions(bounds);
        else
            DrawSuccessActions(bounds);
    }

    private void DrawSuccessActions(Rect bounds)
    {
        Rect revealButton = new Rect(bounds.x + 116, bounds.yMax - 58, 176, 34);
        Rect doneButton = new Rect(revealButton.xMax + 10, revealButton.y, 118, 34);
        if (GUI.Button(revealButton, "在资源管理器中显示", ZMWorldEditorStyles.SecondaryButton) &&
            !string.IsNullOrEmpty(_targetPath))
            EditorUtility.RevealInFinder(_targetPath);
        if (GUI.Button(doneButton, "完成", ZMWorldEditorStyles.PrimaryButton)) Close();
    }

    private void DrawConfirmationActions(Rect bounds)
    {
        Rect cancelButton = new Rect(bounds.x + 190, bounds.yMax - 58, 100, 34);
        Rect confirmButton = new Rect(cancelButton.xMax + 10, cancelButton.y, 120, 34);
        if (GUI.Button(cancelButton, "取消", ZMWorldEditorStyles.SecondaryButton))
            Close();
        if (!GUI.Button(confirmButton, "覆盖文件", ZMWorldEditorStyles.PrimaryButton)) return;

        Action confirmAction = _confirmAction;
        _confirmAction = null;
        Close();
        // 关闭确认窗后再执行文件写入，避免回调期间改变当前 GUI 生命周期。
            EditorApplication.delayCall += () => confirmAction?.Invoke();
    }

    private void EnsureLocalStyles()
    {
        if (_pathStyle != null) return;
        _pathStyle = new GUIStyle(ZMWorldEditorStyles.Body)
        {
            alignment = TextAnchor.UpperLeft,
            wordWrap = true,
            clipping = TextClipping.Clip,
            fontSize = 11,
            padding = new RectOffset(0, 0, 2, 2)
        };
    }

}
#endif
