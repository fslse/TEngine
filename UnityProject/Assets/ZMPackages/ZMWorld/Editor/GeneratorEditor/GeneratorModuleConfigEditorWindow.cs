#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// ZMWorld 生成中心。窗口仅负责配置编辑与生成流程编排，
/// 脚本模板仍由各 Generator 控制器持有，确保生成结果向后兼容。
/// </summary>
public sealed class GeneratorModuleConfigEditorWindow : EditorWindow
{
    public const string ConfigAssetPath =
        "Assets/ZMPackages/ZMWorld/Editor/GeneratorEditor/GeneratorModuleConfig.asset";
    private const string ProtectedModuleName = "NoneWorld";
    private const string ApiDocumentationUrl = "https://www.zm-doc.com/ZMWorld/";

    private enum Page { Workbench, Modules, History, Manual }
    private enum Layer { Message, Logic, Data }

    private GeneratorModuleConfig _config;
    private Page _page;
    private Layer _selectedLayer;
    private string _moduleName = string.Empty;
    private string _worldName = string.Empty;
    private Vector2 _moduleScroll;
    private Vector2 _historyScroll;
    private Vector2 _manualScroll;

    [MenuItem("ZM/ZMWorld Builder Hub", priority = 100)]
    public static void ShowWindow()
    {
        var window = GetWindow<GeneratorModuleConfigEditorWindow>("ZM World 构建中心");
        window.titleContent = new GUIContent("ZM World 构建中心");
        window.minSize = new Vector2(1120, 700);
        window.Show();
    }

    private void OnEnable() => LoadConfiguration();

    private void LoadConfiguration()
    {
        _config = AssetDatabase.LoadAssetAtPath<GeneratorModuleConfig>(ConfigAssetPath);
    }

    private void OnGUI()
    {
        ZMWorldEditorStyles.Ensure();
        EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), ZMWorldEditorStyles.Window);
        DrawHeader();

        if (_config == null)
        {
            DrawMissingConfiguration();
            return;
        }

        Rect sidebar = new Rect(0, 84, 220, position.height - 124);
        EditorGUI.DrawRect(sidebar, ZMWorldEditorStyles.Sidebar);
        EditorGUI.DrawRect(new Rect(sidebar.xMax - 1, sidebar.y, 1, sidebar.height), ZMWorldEditorStyles.Border);

        // 主内容区使用明确高度，避免 ExpandHeight 内容被底部状态栏覆盖。
        GUILayout.BeginArea(new Rect(0, 84, position.width, Mathf.Max(0, position.height - 124)));
        GUILayout.BeginHorizontal();
        DrawNavigation();
        GUILayout.Space(20);
        float pageProgress = ZMWorldEditorAnimation.Tween("ZMWorld.Page", 1f, .2f);
        Color previousColor = GUI.color;
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b,
            previousColor.a * Mathf.Lerp(.35f, 1f, pageProgress));
        GUI.matrix = Matrix4x4.TRS(new Vector3((1f - pageProgress) * 14f, 0, 0),
            Quaternion.identity, Vector3.one) * previousMatrix;
        GUILayout.BeginVertical();
        GUILayout.Space(20);
        switch (_page)
        {
            case Page.Workbench: DrawWorkbench(); break;
            case Page.Modules: DrawModuleConfiguration(); break;
            case Page.History: DrawHistory(); break;
            case Page.Manual: DrawManual(); break;
        }
        GUILayout.EndVertical();
        GUI.matrix = previousMatrix;
        GUI.color = previousColor;
        GUILayout.Space(22);
        GUILayout.EndHorizontal();
        GUILayout.EndArea();

        DrawStatusBar();
    }

    private void DrawHeader()
    {
        Rect header = GUILayoutUtility.GetRect(0, 84, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(header, ZMWorldEditorStyles.Header);
        EditorGUI.DrawRect(new Rect(header.x, header.yMax - 1, header.width, 1), ZMWorldEditorStyles.Border);

        Rect logo = new Rect(header.x + 24, header.y + 18, 48, 48);
        GUI.Box(logo, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(logo.x + 9, logo.y + 9, 30, 30),
            ZMWorldEditorIcons.Icon.World, ZMWorldEditorStyles.Accent, 1.8f);
        GUI.Label(new Rect(header.x + 86, header.y + 14, 360, 32),
            "ZM World 构建中心", ZMWorldEditorStyles.Title);
        GUI.Label(new Rect(header.x + 86, header.y + 45, 420, 20),
            "模块配置 · 分层脚本生成 · World 一键构建", ZMWorldEditorStyles.Hint);

        int moduleCount = _config?.modules?.Length ?? 0;
        const float toolbarHeight = 40f;
        float toolbarY = Mathf.Round(header.center.y - toolbarHeight * .5f);
        Rect badge = new Rect(header.xMax - 154, toolbarY, 128, toolbarHeight);
        GUI.Box(badge, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(badge.x + 13, badge.y + 11, 18, 18),
            ZMWorldEditorIcons.Icon.Module, ZMWorldEditorStyles.Accent, 1.5f);
        GUI.Label(new Rect(badge.x + 39, badge.y, badge.width - 47, badge.height),
            $"{moduleCount} 个模块", new GUIStyle(ZMWorldEditorStyles.Body)
            {
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(98, 172, 250, 255) }
            });
    }

    private void DrawNavigation()
    {
        GUILayout.BeginVertical(GUILayout.Width(220), GUILayout.ExpandHeight(true));
        GUILayout.Space(20);
        DrawNavigationItem(Page.Workbench, "生成工作台", ZMWorldEditorIcons.Icon.Workbench);
        GUILayout.Space(8);
        DrawNavigationItem(Page.Modules, "模块配置", ZMWorldEditorIcons.Icon.Module);
        GUILayout.Space(8);
        DrawNavigationItem(Page.History, "生成记录", ZMWorldEditorIcons.Icon.History);
        GUILayout.Space(8);
        DrawNavigationItem(Page.Manual, "使用手册", ZMWorldEditorIcons.Icon.Book);
        GUILayout.FlexibleSpace();
        GUILayout.Label("  ZMWorld Editor", ZMWorldEditorStyles.Hint, GUILayout.Height(32));
        GUILayout.Space(12);
        GUILayout.EndVertical();
    }

    private void DrawNavigationItem(Page page, string label, ZMWorldEditorIcons.Icon icon)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Space(12);
        Rect rect = GUILayoutUtility.GetRect(196, 48, GUILayout.Width(196), GUILayout.Height(48));
        bool selected = _page == page;
        bool hovered = rect.Contains(Event.current.mousePosition);
        float selection = ZMWorldEditorAnimation.Tween(
            $"ZMWorld.Nav.Selection.{page}", selected ? 1f : 0f, .18f);
        float hover = ZMWorldEditorAnimation.Tween(
            $"ZMWorld.Nav.Hover.{page}", hovered && !selected ? 1f : 0f, .12f);
        if (hover > .001f)
        {
            Color oldColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, hover * .65f);
            GUI.Box(rect, GUIContent.none, ZMWorldEditorStyles.NavigationSelected);
            GUI.color = oldColor;
        }
        if (selection > .001f)
        {
            Color oldColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, selection);
            GUI.Box(rect, GUIContent.none, ZMWorldEditorStyles.NavigationSelected);
            GUI.color = oldColor;
            EditorGUI.DrawRect(new Rect(rect.x, rect.y + 8, Mathf.Lerp(1f, 3f, selection),
                rect.height - 16), new Color(ZMWorldEditorStyles.Accent.r,
                ZMWorldEditorStyles.Accent.g, ZMWorldEditorStyles.Accent.b, selection));
        }
        GUI.Label(rect, label, selected
            ? ZMWorldEditorStyles.NavigationTextSelected
            : ZMWorldEditorStyles.NavigationText);
        ZMWorldEditorIcons.Draw(new Rect(rect.x + 17, rect.y + 15, 18, 18), icon,
            selected ? new Color32(95, 172, 251, 255) : new Color32(157, 167, 179, 255), 1.6f);
        Event currentEvent = Event.current;
        if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0 &&
            rect.Contains(currentEvent.mousePosition))
        {
            NavigateTo(page);
            // 导航在按下阶段完成切换，避免动画 Repaint 期间 IMGUI 丢失 MouseUp。
            currentEvent.Use();
        }
        GUILayout.Space(12);
        GUILayout.EndHorizontal();
    }

    private void NavigateTo(Page page)
    {
        if (_page == page) return;
        _page = page;
        ZMWorldEditorAnimation.Restart("ZMWorld.Page", .2f);
        GUI.FocusControl(null);
        Repaint();
    }

    private void DrawWorkbench()
    {
        GUILayout.Label("生成工作台", ZMWorldEditorStyles.PageTitle, GUILayout.Height(34));
        GUILayout.Label("快速创建分层脚本或完整游戏世界", ZMWorldEditorStyles.Hint, GUILayout.Height(20));
        GUILayout.Space(12);

        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
        DrawLayerGenerator();
        GUILayout.Space(12);
        DrawWorldGenerator();
        GUILayout.EndVertical();
        GUILayout.Space(12);
        DrawModuleOverview();
        GUILayout.EndHorizontal();
    }

    private void DrawLayerGenerator()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        DrawSectionHeading("分层脚本生成", "选择脚本职责层，并在生成前预览代码。",
            ZMWorldEditorIcons.Icon.Code, new Color32(76, 157, 246, 255));
        GUILayout.Space(12);
        GUILayout.Label("模块名称", ZMWorldEditorStyles.Body);
        Rect field = GUILayoutUtility.GetRect(0, 34, GUILayout.ExpandWidth(true));
        _moduleName = ZMWorldEditorStyles.TextField(field, _moduleName);
        DrawPlaceholder(field, _moduleName, "请输入模块名称…");
        GUILayout.Space(14);

        GUILayout.BeginHorizontal();
        DrawLayerCard(Layer.Message, "消息层", "生成 MsgMgr", ZMWorldEditorIcons.Icon.Message,
            new Color32(77, 148, 244, 255));
        GUILayout.Space(10);
        DrawLayerCard(Layer.Logic, "逻辑层", "生成 LogicCtrl", ZMWorldEditorIcons.Icon.Logic,
            new Color32(80, 194, 137, 255));
        GUILayout.Space(10);
        DrawLayerCard(Layer.Data, "数据层", "生成 DataMgr", ZMWorldEditorIcons.Icon.Data,
            new Color32(171, 119, 241, 255));
        GUILayout.EndHorizontal();
        GUILayout.Space(14);

        GUILayout.BeginHorizontal();
        GUILayout.Label(CurrentLayerHint(), ZMWorldEditorStyles.Hint);
        GUILayout.FlexibleSpace();
        using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_moduleName)))
        {
            if (GUILayout.Button("生成所有层", ZMWorldEditorStyles.SecondaryButton, GUILayout.Width(130)))
                GenerateAllLayers();
            GUILayout.Space(8);
            if (GUILayout.Button("生成所选脚本", ZMWorldEditorStyles.PrimaryButton, GUILayout.Width(150)))
                GenerateSelectedLayer();
        }
        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
    }

    private void DrawLayerCard(Layer layer, string title, string description,
        ZMWorldEditorIcons.Icon icon, Color color)
    {
        Rect rect = GUILayoutUtility.GetRect(150, 92, GUILayout.ExpandWidth(true), GUILayout.Height(92));
        bool selected = _selectedLayer == layer;
        if (GUI.Button(rect, GUIContent.none, selected ? ZMWorldEditorStyles.CardSelected : ZMWorldEditorStyles.Card))
            _selectedLayer = layer;
        Rect iconRect = new Rect(rect.x + 16, rect.y + 25, 38, 38);
        GUI.Box(iconRect, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(iconRect.x + 8, iconRect.y + 8, 22, 22), icon, color, 1.7f);
        GUI.Label(new Rect(iconRect.xMax + 12, rect.y + 21, rect.width - 82, 25), title,
            ZMWorldEditorStyles.SectionTitle);
        GUI.Label(new Rect(iconRect.xMax + 12, rect.y + 48, rect.width - 82, 20), description,
            ZMWorldEditorStyles.Hint);
    }

    private void DrawWorldGenerator()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        DrawSectionHeading("构建游戏世界", "生成 World 及 Data、Logic、Msg 三层配套脚本。",
            ZMWorldEditorIcons.Icon.World, new Color32(75, 166, 245, 255));
        GUILayout.Space(12);
        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
        GUILayout.Label("World 名称", ZMWorldEditorStyles.Body);
        Rect field = GUILayoutUtility.GetRect(0, 34, GUILayout.ExpandWidth(true));
        _worldName = ZMWorldEditorStyles.TextField(field, _worldName);
        DrawPlaceholder(field, _worldName, "例如：HallWorld");
        GUILayout.Space(10);
        string worldNamespace = ResolveWorldNamespace(_worldName);
        GUILayout.Label($"命名空间  {(string.IsNullOrEmpty(worldNamespace) ? "等待匹配模块配置" : worldNamespace)}",
            new GUIStyle(ZMWorldEditorStyles.Hint)
            {
                normal = { textColor = string.IsNullOrEmpty(worldNamespace)
                    ? ZMWorldEditorStyles.Muted : new Color32(89, 170, 251, 255) }
            });
        GUILayout.EndVertical();
        GUILayout.Space(18);
        DrawGeneratedFileChecklist();
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        GUILayout.Label("World 名称必须与模块配置中的名称一致。", ZMWorldEditorStyles.Hint);
        GUILayout.FlexibleSpace();
        using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_worldName) ||
                                            string.IsNullOrEmpty(worldNamespace)))
        {
            if (GUILayout.Button("构建完整 World", ZMWorldEditorStyles.PrimaryButton, GUILayout.Width(156)))
                BuildCompleteWorld(worldNamespace);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
    }

    private static void DrawGeneratedFileChecklist()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Badge, GUILayout.Width(185));
        DrawCheckLine("World.cs");
        DrawCheckLine("DataMgr.cs");
        DrawCheckLine("LogicCtrl.cs");
        DrawCheckLine("MsgMgr.cs");
        GUILayout.EndVertical();
    }

    private static void DrawCheckLine(string text)
    {
        GUILayout.BeginHorizontal(GUILayout.Height(23));
        Rect icon = GUILayoutUtility.GetRect(18, 18, GUILayout.Width(18), GUILayout.Height(18));
        ZMWorldEditorIcons.Draw(icon, ZMWorldEditorIcons.Icon.Success,
            new Color32(76, 157, 246, 255), 1.5f);
        GUILayout.Space(6);
        GUILayout.Label(text, ZMWorldEditorStyles.Body, GUILayout.Height(18));
        GUILayout.EndHorizontal();
    }

    private void DrawModuleOverview()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.Width(278), GUILayout.ExpandHeight(true));
        GUILayout.Label("世界概览", ZMWorldEditorStyles.SectionTitle);
        GUILayout.Label("当前可用世界与命名空间", ZMWorldEditorStyles.Hint);
        GUILayout.Space(12);

        GeneratorModuleConfig.ModuleInfo[] modules = _config.modules ?? Array.Empty<GeneratorModuleConfig.ModuleInfo>();
        foreach (GeneratorModuleConfig.ModuleInfo module in modules.Take(6))
        {
            Rect row = GUILayoutUtility.GetRect(0, 58, GUILayout.ExpandWidth(true));
            GUI.Box(row, GUIContent.none, ZMWorldEditorStyles.Badge);
            ZMWorldEditorIcons.Draw(new Rect(row.x + 12, row.y + 15, 28, 28),
                ZMWorldEditorIcons.Icon.Module, new Color32(83, 156, 242, 255), 1.6f);
            GUI.Label(new Rect(row.x + 52, row.y + 8, row.width - 72, 22),
                module?.moduleName ?? "未命名模块", ZMWorldEditorStyles.Body);
            GUI.Label(new Rect(row.x + 52, row.y + 30, row.width - 72, 18),
                module?.moduleNamespace ?? "未配置命名空间", ZMWorldEditorStyles.Hint);
            EditorGUI.DrawRect(new Rect(row.xMax - 18, row.center.y - 3, 6, 6),
                string.IsNullOrWhiteSpace(module?.moduleNamespace)
                    ? new Color32(120, 128, 139, 255) : new Color32(80, 197, 125, 255));
            GUILayout.Space(7);
        }
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("管理模块", ZMWorldEditorStyles.SecondaryButton))
            NavigateTo(Page.Modules);
        GUILayout.EndVertical();
    }

    private void DrawModuleConfiguration()
    {
        GUILayout.Label("模块配置", ZMWorldEditorStyles.PageTitle, GUILayout.Height(34));
        GUILayout.Label("维护脚本输出目录、World 名称与对应命名空间。", ZMWorldEditorStyles.Hint);
        GUILayout.Space(12);

        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        DrawSectionHeading("脚本输出目录", "相对于 Assets 的目录，生成时自动创建缺失文件夹。",
            ZMWorldEditorIcons.Icon.Folder, new Color32(76, 157, 246, 255));
        GUILayout.Space(10);
        Rect path = GUILayoutUtility.GetRect(0, 34, GUILayout.ExpandWidth(true));
        string newPath = ZMWorldEditorStyles.TextField(path, _config.savePath);
        if (newPath != _config.savePath) SetSavePath(newPath);
        GUILayout.EndVertical();
        GUILayout.Space(12);

        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical();
        GUILayout.Label("游戏模块", ZMWorldEditorStyles.SectionTitle);
        GUILayout.Label($"{(_config.modules?.Length ?? 0)} 个模块", ZMWorldEditorStyles.Hint);
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("添加模块", ZMWorldEditorStyles.PrimaryButton, GUILayout.Width(100)))
            AddModule();
        GUILayout.EndHorizontal();
        GUILayout.Space(10);

        _moduleScroll = GUILayout.BeginScrollView(_moduleScroll);
        GeneratorModuleConfig.ModuleInfo[] modules = _config.modules ?? Array.Empty<GeneratorModuleConfig.ModuleInfo>();
        for (int i = 0; i < modules.Length; i++)
        {
            if (DrawModuleRow(i, modules[i])) break;
            GUILayout.Space(7);
        }
        if (modules.Length == 0)
            GUILayout.Label("尚未配置模块。添加模块后才能构建完整 World。",
                new GUIStyle(ZMWorldEditorStyles.Badge)
                {
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = ZMWorldEditorStyles.Muted }
                }, GUILayout.Height(56));
        GUILayout.EndScrollView();
        GUILayout.EndVertical();
    }

    private bool DrawModuleRow(int index, GeneratorModuleConfig.ModuleInfo module)
    {
        bool isProtected = IsProtectedModule(module);
        Rect row = GUILayoutUtility.GetRect(0, 58, GUILayout.ExpandWidth(true));
        GUI.Box(row, GUIContent.none, ZMWorldEditorStyles.Badge);
        GUI.Label(new Rect(row.x + 12, row.y, 30, row.height), (index + 1).ToString("00"),
            new GUIStyle(ZMWorldEditorStyles.Hint) { alignment = TextAnchor.MiddleCenter });
        Rect nameRect = new Rect(row.x + 50, row.y + 12, 240, 34);
        Rect namespaceRect = new Rect(nameRect.xMax + 10, row.y + 12, row.width - 358, 34);
        Rect deleteRect = new Rect(row.xMax - 46, row.y + 12, 34, 34);
        string name;
        string moduleNamespace;
        using (new EditorGUI.DisabledScope(isProtected))
        {
            name = ZMWorldEditorStyles.TextField(nameRect, module?.moduleName);
            moduleNamespace = ZMWorldEditorStyles.TextField(namespaceRect, module?.moduleNamespace);
        }
        if (!isProtected && (name != module?.moduleName || moduleNamespace != module?.moduleNamespace))
            UpdateModule(index, name, moduleNamespace);
        if (isProtected)
        {
            GUI.Label(new Rect(nameRect.x + 92, nameRect.y, nameRect.width - 104, nameRect.height),
                "系统保留", new GUIStyle(ZMWorldEditorStyles.Hint)
                {
                    alignment = TextAnchor.MiddleRight,
                    fontSize = 10,
                    normal = { textColor = new Color32(105, 169, 237, 255) }
                });
            GUI.Box(deleteRect, GUIContent.none, ZMWorldEditorStyles.IconButton);
            ZMWorldEditorIcons.Draw(Centered(deleteRect, 18), ZMWorldEditorIcons.Icon.Lock,
                new Color32(119, 178, 241, 255), 1.5f);
        }
        else if (GUI.Button(deleteRect, "×", ZMWorldEditorStyles.DeleteButton))
        {
            RemoveModule(index);
            return true;
        }
        return false;
    }

    private void DrawHistory()
    {
        IReadOnlyList<ZMWorldGenerationHistory.Entry> records = ZMWorldGenerationHistory.Entries;
        GUILayout.Label("生成记录", ZMWorldEditorStyles.PageTitle, GUILayout.Height(34));
        GUILayout.Label("仅记录当前 Unity Editor 会话中的生成操作。", ZMWorldEditorStyles.Hint);
        GUILayout.Space(12);
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        GUILayout.BeginHorizontal();
        GUILayout.Label($"{records.Count} 条记录", ZMWorldEditorStyles.SectionTitle);
        GUILayout.FlexibleSpace();
        using (new EditorGUI.DisabledScope(records.Count == 0))
        {
            if (GUILayout.Button("清空记录", ZMWorldEditorStyles.SecondaryButton, GUILayout.Width(92)))
                ZMWorldGenerationHistory.Clear();
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        _historyScroll = GUILayout.BeginScrollView(_historyScroll);
        if (records.Count == 0)
            GUILayout.Label("还没有生成记录。完成一次脚本或 World 生成后会显示在这里。",
                new GUIStyle(ZMWorldEditorStyles.Badge)
                {
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = ZMWorldEditorStyles.Muted }
                }, GUILayout.Height(60));
        for (int i = records.Count - 1; i >= 0; i--)
            DrawHistoryRow(records[i]);
        GUILayout.EndScrollView();
        GUILayout.EndVertical();
    }

    private void DrawManual()
    {
        GUILayout.BeginHorizontal(GUILayout.Height(54));
        GUILayout.BeginVertical();
        GUILayout.Label("使用手册", ZMWorldEditorStyles.PageTitle, GUILayout.Height(34));
        GUILayout.Label("从模块配置到脚本生成的完整工作流程", ZMWorldEditorStyles.Hint,
            GUILayout.Height(20));
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        GUILayout.Space(12);
        if (GUILayout.Button("打开 API 文档", ZMWorldEditorStyles.PrimaryButton,
                GUILayout.Width(146), GUILayout.Height(36)))
            Application.OpenURL(ApiDocumentationUrl);
        GUILayout.EndHorizontal();
        GUILayout.Space(12);

        _manualScroll = GUILayout.BeginScrollView(_manualScroll);
        DrawManualQuickStart();
        GUILayout.Space(12);
        GUILayout.BeginHorizontal();
        DrawManualSection("分层脚本生成", ZMWorldEditorIcons.Icon.Code,
            new Color32(76, 157, 246, 255),
            "适合为已有世界补充单个或全部职责层。\n\n" +
            "1. 输入业务名称，例如 Login。\n" +
            "2. 选择消息层、逻辑层或数据层。\n" +
            "3. 单层使用“生成所选脚本”；批量使用“生成所有层”。\n" +
            "4. 在预览窗口选择目标世界，确认命名空间后生成。");
        GUILayout.Space(12);
        DrawManualSection("完整 World 构建", ZMWorldEditorIcons.Icon.World,
            new Color32(80, 194, 137, 255),
            "适合一次创建完整的世界入口与三层配套脚本。\n\n" +
            "1. World 名称必须与模块配置中的名称一致。\n" +
            "2. 系统自动匹配该世界的命名空间。\n" +
            "3. 构建后生成 World、DataMgr、LogicCtrl 和 MsgMgr。");
        GUILayout.EndHorizontal();
        GUILayout.Space(12);
        GUILayout.BeginHorizontal();
        DrawManualSection("模块与命名空间", ZMWorldEditorIcons.Icon.Module,
            new Color32(171, 119, 241, 255),
            "模块配置决定脚本归属目录和 namespace。\n\n" +
            "• 模块名称用于创建世界目录。\n" +
            "• 命名空间会在预览时自动写入代码。\n" +
            "• NoneWorld 为系统保留项，禁止修改或删除。");
        GUILayout.Space(12);
        DrawManualSection("输出与覆盖规则", ZMWorldEditorIcons.Icon.Folder,
            new Color32(241, 174, 78, 255),
            "所有脚本仅允许生成到 Assets 目录内。\n\n" +
            "• 输出根目录由模块配置中的输出目录决定。\n" +
            "• 同名文件不会静默覆盖，必须明确确认。\n" +
            "• 生成结果与失败信息可在“生成记录”中查看。");
        GUILayout.EndHorizontal();
        GUILayout.Space(18);
        GUILayout.EndScrollView();
    }

    private static void DrawManualQuickStart()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card);
        DrawSectionHeading("快速开始", "推荐按以下顺序完成首次配置。",
            ZMWorldEditorIcons.Icon.Success, new Color32(80, 197, 125, 255));
        GUILayout.Space(12);
        GUILayout.BeginHorizontal();
        DrawManualStep("01", "配置模块", "创建世界名称与命名空间");
        GUILayout.Space(10);
        DrawManualStep("02", "设置目录", "确认脚本输出根目录");
        GUILayout.Space(10);
        DrawManualStep("03", "生成预览", "检查代码与目标世界");
        GUILayout.Space(10);
        DrawManualStep("04", "确认结果", "查看提示与生成记录");
        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
    }

    private static void DrawManualStep(string number, string title, string description)
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Badge, GUILayout.Height(72),
            GUILayout.ExpandWidth(true));
        GUILayout.Label(number, new GUIStyle(ZMWorldEditorStyles.SectionTitle)
        {
            normal = { textColor = ZMWorldEditorStyles.Accent }
        }, GUILayout.Height(20));
        GUILayout.Label(title, ZMWorldEditorStyles.Body, GUILayout.Height(19));
        GUILayout.Label(description, ZMWorldEditorStyles.Hint, GUILayout.Height(17));
        GUILayout.EndVertical();
    }

    private static void DrawManualSection(string title, ZMWorldEditorIcons.Icon icon,
        Color accent, string content)
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.Height(190),
            GUILayout.ExpandWidth(true));
        DrawSectionHeading(title, string.Empty, icon, accent);
        GUILayout.Space(8);
        GUILayout.Label(content, new GUIStyle(ZMWorldEditorStyles.Body)
        {
            wordWrap = true,
            alignment = TextAnchor.UpperLeft
        }, GUILayout.ExpandHeight(true));
        GUILayout.EndVertical();
    }

    private static void DrawHistoryRow(ZMWorldGenerationHistory.Entry record)
    {
        Rect row = GUILayoutUtility.GetRect(0, 54, GUILayout.ExpandWidth(true));
        GUI.Box(row, GUIContent.none, ZMWorldEditorStyles.Badge);
        Color color = record.success ? new Color32(80, 197, 125, 255) : new Color32(232, 111, 117, 255);
        ZMWorldEditorIcons.Draw(new Rect(row.x + 14, row.y + 17, 20, 20),
            record.success ? ZMWorldEditorIcons.Icon.Success : ZMWorldEditorIcons.Icon.History, color, 1.6f);
        GUI.Label(new Rect(row.x + 46, row.y + 6, 150, 22), record.operation, ZMWorldEditorStyles.Body);
        GUI.Label(new Rect(row.x + 46, row.y + 28, row.width - 180, 18), record.target, ZMWorldEditorStyles.Hint);
        GUI.Label(new Rect(row.xMax - 120, row.y, 106, row.height), record.Time.ToString("HH:mm:ss"),
            new GUIStyle(ZMWorldEditorStyles.Hint) { alignment = TextAnchor.MiddleRight });
        GUILayout.Space(6);
    }

    private void DrawStatusBar()
    {
        Rect bar = new Rect(0, position.height - 40, position.width, 40);
        EditorGUI.DrawRect(bar, ZMWorldEditorStyles.Header);
        EditorGUI.DrawRect(new Rect(bar.x, bar.y, bar.width, 1), ZMWorldEditorStyles.Border);
        ZMWorldEditorIcons.Draw(new Rect(bar.x + 24, bar.y + 11, 18, 18),
            ZMWorldEditorIcons.Icon.Folder, new Color32(174, 184, 196, 255), 1.5f);
        GUI.Label(new Rect(bar.x + 52, bar.y, 92, bar.height), "输出目录", ZMWorldEditorStyles.Hint);
        GUI.Label(new Rect(bar.x + 130, bar.y, bar.width - 260, bar.height),
            $"Assets/{(_config?.savePath ?? "HotScripts")}", new GUIStyle(ZMWorldEditorStyles.Body)
            {
                normal = { textColor = new Color32(91, 169, 250, 255) }
            });
        ZMWorldEditorIcons.Draw(new Rect(bar.xMax - 86, bar.y + 11, 18, 18),
            ZMWorldEditorIcons.Icon.Success, new Color32(80, 197, 125, 255), 1.5f);
        GUI.Label(new Rect(bar.xMax - 62, bar.y, 42, bar.height), "就绪", ZMWorldEditorStyles.Hint);
    }

    private void DrawMissingConfiguration()
    {
        GUILayout.Space(80);
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.Width(620), GUILayout.Height(190));
        GUILayout.Label("未找到 GeneratorModuleConfig", ZMWorldEditorStyles.PageTitle);
        GUILayout.Space(8);
        GUILayout.Label($"预期路径：{ConfigAssetPath}", ZMWorldEditorStyles.Hint);
        GUILayout.Label("请恢复配置资产后点击重新加载。", ZMWorldEditorStyles.Body);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("重新加载", ZMWorldEditorStyles.PrimaryButton))
            LoadConfiguration();
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private static void DrawSectionHeading(string title, string hint, ZMWorldEditorIcons.Icon icon, Color color)
    {
        GUILayout.BeginHorizontal(GUILayout.Height(42));
        Rect iconRect = GUILayoutUtility.GetRect(36, 36, GUILayout.Width(36), GUILayout.Height(36));
        GUI.Box(iconRect, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(iconRect.x + 8, iconRect.y + 8, 20, 20), icon, color, 1.6f);
        GUILayout.Space(8);
        GUILayout.BeginVertical();
        GUILayout.Label(title, ZMWorldEditorStyles.SectionTitle, GUILayout.Height(21));
        GUILayout.Label(hint, ZMWorldEditorStyles.Hint, GUILayout.Height(18));
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
    }

    private static void DrawPlaceholder(Rect rect, string value, string placeholder)
    {
        if (!string.IsNullOrEmpty(value)) return;
        GUI.Label(new Rect(rect.x + 12, rect.y, rect.width - 24, rect.height), placeholder,
            new GUIStyle(ZMWorldEditorStyles.Hint) { alignment = TextAnchor.MiddleLeft });
    }

    private string CurrentLayerHint() => _selectedLayer switch
    {
        Layer.Message => "将生成网络消息层脚本",
        Layer.Logic => "将生成业务逻辑层脚本",
        _ => "将生成数据管理层脚本"
    };

    private void GenerateSelectedLayer()
    {
        string name = _moduleName.Trim();
        switch (_selectedLayer)
        {
            case Layer.Message: GeneratorMsgCtrl.AutoGeneratorMsgScripts(string.Empty, name + "MsgMgr"); break;
            case Layer.Logic: GeneratorLogicCtrl.AutoGeneratorLogicScripts(string.Empty, name + "LogicCtrl"); break;
            case Layer.Data: GeneratorDataCtrl.AutoGeneratorDataScripts(string.Empty, name + "DataMgr"); break;
        }
    }

    private void GenerateAllLayers()
    {
        string name = _moduleName.Trim();
        GeneratorModuleWindow.ShowAllLayers(name);
    }

    private void BuildCompleteWorld(string worldNamespace)
    {
        string worldName = _worldName.Trim();
        try
        {
            string scriptName = worldName.EndsWith("World", StringComparison.Ordinal)
                ? worldName.Substring(0, worldName.Length - "World".Length) : worldName;
            GeneratorDataCtrl.AutoGeneratorDataScripts(worldName, scriptName + "DataMgr", worldNamespace, true);
            GeneratorLogicCtrl.AutoGeneratorLogicScripts(worldName, scriptName + "LogicCtrl", worldNamespace, true);
            GeneratorMsgCtrl.AutoGeneratorMsgScripts(worldName, scriptName + "MsgMgr", worldNamespace, true);
            CreateWorldScript(worldName, worldNamespace);
            ZMWorldGenerationHistory.Add("构建完整 World", worldName, true);
        }
        catch (Exception exception)
        {
            ZMWorldGenerationHistory.Add("构建完整 World", worldName, false);
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("构建失败", $"构建 {worldName} 时发生错误：\n{exception.Message}", "确定");
        }
    }

    private string ResolveWorldNamespace(string worldName)
    {
        if (string.IsNullOrWhiteSpace(worldName) || _config?.modules == null) return string.Empty;
        GeneratorModuleConfig.ModuleInfo module = _config.modules.FirstOrDefault(item =>
            item != null && string.Equals(item.moduleName, worldName.Trim(), StringComparison.OrdinalIgnoreCase));
        return module?.moduleNamespace ?? string.Empty;
    }

    private void SetSavePath(string value)
    {
        Undo.RecordObject(_config, "修改 ZMWorld 输出目录");
        _config.savePath = value;
        EditorUtility.SetDirty(_config);
    }

    private void AddModule()
    {
        Undo.RecordObject(_config, "添加 ZMWorld 模块");
        var modules = (_config.modules ?? Array.Empty<GeneratorModuleConfig.ModuleInfo>()).ToList();
        modules.Add(new GeneratorModuleConfig.ModuleInfo());
        _config.modules = modules.ToArray();
        EditorUtility.SetDirty(_config);
    }

    private void UpdateModule(int index, string moduleName, string moduleNamespace)
    {
        if (_config.modules == null || index < 0 || index >= _config.modules.Length) return;
        if (IsProtectedModule(_config.modules[index])) return;
        Undo.RecordObject(_config, "修改 ZMWorld 模块");
        _config.modules[index] ??= new GeneratorModuleConfig.ModuleInfo();
        _config.modules[index].moduleName = moduleName;
        _config.modules[index].moduleNamespace = moduleNamespace;
        EditorUtility.SetDirty(_config);
    }

    private void RemoveModule(int index)
    {
        if (_config.modules == null || index < 0 || index >= _config.modules.Length) return;
        if (IsProtectedModule(_config.modules[index])) return;
        Undo.RecordObject(_config, "删除 ZMWorld 模块");
        var modules = _config.modules.ToList();
        modules.RemoveAt(index);
        _config.modules = modules.ToArray();
        EditorUtility.SetDirty(_config);
    }

    private static bool IsProtectedModule(GeneratorModuleConfig.ModuleInfo module)
    {
        return module != null &&
               string.Equals(module.moduleName, ProtectedModuleName, StringComparison.OrdinalIgnoreCase);
    }

    private void CreateWorldScript(string worldName, string worldNamespace)
    {
        string relativePath = string.IsNullOrWhiteSpace(_config.savePath) ? "HotScripts" : _config.savePath.Trim();
        string saveFolder = Path.GetFullPath(Path.Combine(Application.dataPath, relativePath, worldName));
        string assetsRoot = Path.GetFullPath(Application.dataPath);
        if (!saveFolder.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("脚本输出路径必须位于 Assets 目录内。");

        Directory.CreateDirectory(saveFolder);
        string candidateFullPath = Path.Combine(saveFolder, worldName + ".cs");
        string candidateAssetPath = "Assets/" + candidateFullPath
            .Substring(assetsRoot.Length)
            .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Replace('\\', '/');
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(candidateAssetPath);
        string projectRoot = Directory.GetParent(Application.dataPath)?.FullName
            ?? throw new InvalidOperationException("无法解析 Unity 项目根目录。");
        string filePath = Path.GetFullPath(Path.Combine(projectRoot, assetPath));
        string scriptContent =
$@"namespace {worldNamespace}
{{
    public class {worldName} : World
    {{
        public override void OnCreate()
        {{
            base.OnCreate();
        }}

        public override void OnDestroy()
        {{
            base.OnDestroy();
        }}

        public override void OnUpdate()
        {{
            base.OnUpdate();
        }}

        public override void OnDestroyPostProcess(object args)
        {{
            base.OnDestroyPostProcess(args);
        }}
    }}
}}";
        File.WriteAllText(filePath, scriptContent);
        AssetDatabase.ImportAsset(assetPath);
        AssetDatabase.Refresh();
        Debug.Log($"[ZMWorld] 世界脚本已生成：{filePath}");
    }

    private static Rect Centered(Rect outer, float size)
    {
        return new Rect(Mathf.Round(outer.center.x - size * .5f),
            Mathf.Round(outer.center.y - size * .5f), size, size);
    }
}
#endif
