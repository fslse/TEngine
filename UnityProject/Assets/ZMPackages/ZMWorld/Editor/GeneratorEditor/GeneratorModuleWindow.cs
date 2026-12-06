#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 生成前的代码预览与模块选择窗口。
/// 自动生成路径保持无交互执行；手动生成在覆盖已有文件前要求确认。
/// </summary>
public sealed class GeneratorModuleWindow : EditorWindow
{
    private sealed class BatchScript
    {
        internal string Title;
        internal string FileName;
        internal string Folder;
        internal string Content;
        internal string FilePath;
    }

    private static readonly string[] LayerFolders = { "DataLayer", "MsgLayer", "LogicLayer" };
    private static readonly Regex NamespaceDeclarationRegex = new(
        @"(?m)^(\s*namespace\s+)[A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)*\s*$",
        RegexOptions.Compiled);

    public GeneratorModuleConfig moduleConfig;
    private bool _isAutoGenerator;
    private string _scriptText = string.Empty;
    private string _filePath = string.Empty;
    private string _fileName = string.Empty;
    private Vector2 _codeScroll;
    private Vector2 _moduleScroll;
    private int _selectedModuleIndex = -1;
    private BatchScript[] _batchScripts;
    private int _selectedBatchIndex;

    public static void ShowWindow(string content, string fileName)
    {
        GeneratorModuleWindow window = GetWindow<GeneratorModuleWindow>(false, "ZMWorld 脚本生成器");
        window.minSize = new Vector2(1040, 680);
        window.moduleConfig = AssetDatabase.LoadAssetAtPath<GeneratorModuleConfig>(
            GeneratorModuleConfigEditorWindow.ConfigAssetPath);
        window._isAutoGenerator = false;
        window._scriptText = content ?? string.Empty;
        window._fileName = fileName ?? string.Empty;
        window._filePath = string.Empty;
        window._selectedModuleIndex = -1;
        window._batchScripts = null;
        window.Show();
    }

    /// <summary>在一个预览窗口中展示并批量生成 Data、Msg、Logic 三层脚本。</summary>
    public static void ShowAllLayers(string scriptBaseName)
    {
        string safeName = scriptBaseName?.Trim() ?? string.Empty;
        GeneratorModuleWindow window = GetWindow<GeneratorModuleWindow>(false, "ZMWorld 脚本生成器");
        window.minSize = new Vector2(1040, 680);
        window.moduleConfig = AssetDatabase.LoadAssetAtPath<GeneratorModuleConfig>(
            GeneratorModuleConfigEditorWindow.ConfigAssetPath);
        window._isAutoGenerator = false;
        window._selectedModuleIndex = -1;
        window._selectedBatchIndex = 0;
        window._batchScripts = new[]
        {
            new BatchScript
            {
                Title = "数据层", FileName = safeName + "DataMgr.cs", Folder = "DataLayer",
                Content = GeneratorDataCtrl.GeneratorDataScripts(safeName + "DataMgr")
            },
            new BatchScript
            {
                Title = "消息层", FileName = safeName + "MsgMgr.cs", Folder = "MsgLayer",
                Content = GeneratorMsgCtrl.GeneratorMsgScripts(safeName + "MsgMgr")
            },
            new BatchScript
            {
                Title = "逻辑层", FileName = safeName + "LogicCtrl.cs", Folder = "LogicLayer",
                Content = GeneratorLogicCtrl.GeneratorLogicScripts(safeName + "LogicCtrl")
            }
        };
        window.LoadBatchPreview(0);
        window.Show();
    }

    public static void ShowWindow(string content, string fileName, string worldName,
        bool isAutoGenerator, string folder)
    {
        GeneratorModuleWindow window = GetWindow<GeneratorModuleWindow>(false, "ZMWorld 脚本生成器");
        window.minSize = new Vector2(1040, 680);
        window._scriptText = content ?? string.Empty;
        window._fileName = fileName ?? string.Empty;
        window._isAutoGenerator = isAutoGenerator;
        window.moduleConfig = AssetDatabase.LoadAssetAtPath<GeneratorModuleConfig>(
            GeneratorModuleConfigEditorWindow.ConfigAssetPath);

        if (isAutoGenerator)
        {
            if (window.moduleConfig == null)
            {
                Debug.LogError("[ZMWorld] 未找到 GeneratorModuleConfig，无法自动生成脚本。");
                window.Close();
                return;
            }
            window._filePath = BuildFilePath(window.moduleConfig, worldName, folder, window._fileName);
            window.CreateScripts();
        }
        else
        {
            window.Show();
        }
    }

    private void OnEnable()
    {
        if (moduleConfig == null)
            moduleConfig = AssetDatabase.LoadAssetAtPath<GeneratorModuleConfig>(
                GeneratorModuleConfigEditorWindow.ConfigAssetPath);
    }

    private void OnGUI()
    {
        ZMWorldEditorStyles.Ensure();
        EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), ZMWorldEditorStyles.Window);
        DrawHeader();
        if (moduleConfig == null)
        {
            DrawMissingConfiguration();
            return;
        }

        // 中间工作区固定在标题栏与底部路径栏之间，代码内容只在自身滚动区扩展。
        GUILayout.BeginArea(new Rect(0, 78, position.width, Mathf.Max(0, position.height - 156)));
        GUILayout.BeginHorizontal();
        GUILayout.Space(22);
        GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
        GUILayout.Space(18);
        DrawCodePreview();
        GUILayout.EndVertical();
        GUILayout.Space(12);
        GUILayout.BeginVertical(GUILayout.Width(290));
        GUILayout.Space(18);
        DrawModuleSelection();
        GUILayout.EndVertical();
        GUILayout.Space(22);
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        DrawFooter();
    }

    private void DrawHeader()
    {
        Rect header = GUILayoutUtility.GetRect(0, 78, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(header, ZMWorldEditorStyles.Header);
        EditorGUI.DrawRect(new Rect(header.x, header.yMax - 1, header.width, 1), ZMWorldEditorStyles.Border);
        Rect icon = new Rect(header.x + 24, header.y + 18, 42, 42);
        GUI.Box(icon, GUIContent.none, ZMWorldEditorStyles.Badge);
        ZMWorldEditorIcons.Draw(new Rect(icon.x + 9, icon.y + 9, 24, 24),
            ZMWorldEditorIcons.Icon.Code, ZMWorldEditorStyles.Accent, 1.8f);
        GUI.Label(new Rect(header.x + 80, header.y + 12, 360, 30),
            "脚本生成预览", ZMWorldEditorStyles.Title);
        GUI.Label(new Rect(header.x + 80, header.y + 42, 520, 20),
            string.IsNullOrEmpty(_fileName) ? "选择目标世界并确认生成内容" : _fileName,
            ZMWorldEditorStyles.Hint);
    }

    private void DrawCodePreview()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.ExpandHeight(true));
        GUILayout.BeginHorizontal();
        GUILayout.Label("代码预览", ZMWorldEditorStyles.SectionTitle);
        if (_batchScripts != null)
        {
            GUILayout.Space(16);
            for (int index = 0; index < _batchScripts.Length; index++)
            {
                GUIStyle style = index == _selectedBatchIndex
                    ? ZMWorldEditorStyles.PrimaryButton
                    : ZMWorldEditorStyles.SecondaryButton;
                if (GUILayout.Button(_batchScripts[index].Title, style,
                        GUILayout.Width(72), GUILayout.Height(28)))
                    SelectBatchPreview(index);
            }
        }
        GUILayout.FlexibleSpace();
        GUILayout.Label($"{CountLines(_scriptText)} 行", ZMWorldEditorStyles.Hint);
        GUILayout.EndHorizontal();
        GUILayout.Space(8);
        _codeScroll = GUILayout.BeginScrollView(_codeScroll, GUILayout.ExpandHeight(true));
        float codeContentHeight = Mathf.Max(420f, CountLines(_scriptText) * 16f + 28f);
        _scriptText = EditorGUILayout.TextArea(_scriptText ?? string.Empty,
            ZMWorldEditorStyles.CodeArea, GUILayout.Height(codeContentHeight));
        GUILayout.EndScrollView();
        GUILayout.EndVertical();
    }

    private void DrawModuleSelection()
    {
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.ExpandHeight(true));
        GUILayout.Label("目标世界", ZMWorldEditorStyles.SectionTitle);
        GUILayout.Label("选择脚本所属世界，命名空间将自动替换。", ZMWorldEditorStyles.Hint);
        GUILayout.Space(10);

        GeneratorModuleConfig.ModuleInfo[] modules =
            moduleConfig.modules ?? Array.Empty<GeneratorModuleConfig.ModuleInfo>();
        _moduleScroll = GUILayout.BeginScrollView(_moduleScroll);
        for (int index = 0; index < modules.Length; index++)
            DrawModuleOption(index, modules[index]);
        GUILayout.EndScrollView();
        GUILayout.FlexibleSpace();
        GUILayout.Label(_selectedModuleIndex < 0 ? "尚未选择世界" : "已选择 1 个目标世界",
            ZMWorldEditorStyles.Hint);
        GUILayout.EndVertical();
    }

    private void DrawModuleOption(int index, GeneratorModuleConfig.ModuleInfo module)
    {
        bool selected = _selectedModuleIndex == index;
        Rect row = GUILayoutUtility.GetRect(0, 64, GUILayout.ExpandWidth(true));
        if (GUI.Button(row, GUIContent.none,
                selected ? ZMWorldEditorStyles.CardSelected : ZMWorldEditorStyles.Badge))
            SelectModule(index);

        Rect toggle = new Rect(row.x + 12, row.center.y - 10, 20, 20);
        bool next = ZMWorldEditorStyles.Toggle(toggle, selected);
        if (next != selected)
        {
            if (next) SelectModule(index);
            else
            {
                _selectedModuleIndex = -1;
                _filePath = string.Empty;
            }
        }
        GUI.Label(new Rect(row.x + 44, row.y + 8, row.width - 56, 22),
            module?.moduleName ?? "未命名模块", ZMWorldEditorStyles.Body);
        GUI.Label(new Rect(row.x + 44, row.y + 32, row.width - 56, 18),
            module?.moduleNamespace ?? "未配置命名空间", ZMWorldEditorStyles.Hint);
        GUILayout.Space(7);
    }

    private void DrawFooter()
    {
        Rect footer = new Rect(0, position.height - 78, position.width, 78);
        EditorGUI.DrawRect(footer, ZMWorldEditorStyles.Header);
        EditorGUI.DrawRect(new Rect(footer.x, footer.y, footer.width, 1), ZMWorldEditorStyles.Border);
        ZMWorldEditorIcons.Draw(new Rect(footer.x + 24, footer.y + 18, 20, 20),
            ZMWorldEditorIcons.Icon.Folder, new Color32(170, 181, 194, 255), 1.6f);
        GUI.Label(new Rect(footer.x + 54, footer.y + 8, 100, 24), "脚本生成路径",
            ZMWorldEditorStyles.Hint);
        GUI.Label(new Rect(footer.x + 54, footer.y + 31, footer.width - 250, 25),
            string.IsNullOrEmpty(_filePath) ? "选择目标世界后自动生成路径" : _filePath,
            new GUIStyle(ZMWorldEditorStyles.Body)
            {
                clipping = TextClipping.Clip,
                normal = { textColor = string.IsNullOrEmpty(_filePath)
                    ? ZMWorldEditorStyles.Muted : new Color32(91, 169, 250, 255) }
            });
        Rect button = new Rect(footer.xMax - 174, footer.y + 22, 146, 36);
        using (new EditorGUI.DisabledScope(_selectedModuleIndex < 0 || string.IsNullOrWhiteSpace(_filePath)))
        {
            if (GUI.Button(button, "生成脚本", ZMWorldEditorStyles.PrimaryButton))
                CreateScripts();
        }
    }

    private void DrawMissingConfiguration()
    {
        GUILayout.Space(70);
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.BeginVertical(ZMWorldEditorStyles.Card, GUILayout.Width(560), GUILayout.Height(170));
        GUILayout.Label("缺少 GeneratorModuleConfig", ZMWorldEditorStyles.PageTitle);
        GUILayout.Label("无法选择目标世界，请先恢复或创建配置资产。", ZMWorldEditorStyles.Hint);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("关闭", ZMWorldEditorStyles.SecondaryButton)) Close();
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private void SelectModule(int index)
    {
        if (moduleConfig.modules == null || index < 0 || index >= moduleConfig.modules.Length) return;
        GeneratorModuleConfig.ModuleInfo target = moduleConfig.modules[index];
        if (target == null) return;

        _selectedModuleIndex = index;
        string targetNamespace = target.moduleNamespace ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(targetNamespace))
        {
            if (_batchScripts != null)
            {
                SaveCurrentBatchPreview();
                foreach (BatchScript script in _batchScripts)
                    script.Content = ReplaceNamespace(script.Content, targetNamespace, script.FileName);
                LoadBatchPreview(_selectedBatchIndex);
            }
            else
                _scriptText = ReplaceNamespace(_scriptText, targetNamespace, _fileName);
        }

        if (_batchScripts != null)
        {
            foreach (BatchScript script in _batchScripts)
                script.FilePath = BuildFilePath(moduleConfig, target.moduleName,
                    script.Folder, script.FileName);
            _filePath = _batchScripts[_selectedBatchIndex].FilePath;
        }
        else
        {
            string folder = ResolveLayerFolder(_fileName);
            _filePath = BuildFilePath(moduleConfig, target.moduleName, folder, _fileName);
        }
        Repaint();
    }

    private static string ReplaceNamespace(string content, string targetNamespace, string fileName)
    {
        Match namespaceMatch = NamespaceDeclarationRegex.Match(content ?? string.Empty);
        if (namespaceMatch.Success)
            return NamespaceDeclarationRegex.Replace(content,
                match => match.Groups[1].Value + targetNamespace.Trim(), 1);
        Debug.LogWarning($"[ZMWorld] 脚本 {fileName} 中未找到 namespace 声明，无法替换为 {targetNamespace}。");
        return content ?? string.Empty;
    }

    private void SelectBatchPreview(int index)
    {
        if (_batchScripts == null || index < 0 || index >= _batchScripts.Length ||
            index == _selectedBatchIndex) return;
        SaveCurrentBatchPreview();
        LoadBatchPreview(index);
    }

    private void SaveCurrentBatchPreview()
    {
        if (_batchScripts == null || _selectedBatchIndex < 0 ||
            _selectedBatchIndex >= _batchScripts.Length) return;
        _batchScripts[_selectedBatchIndex].Content = _scriptText ?? string.Empty;
    }

    private void LoadBatchPreview(int index)
    {
        _selectedBatchIndex = index;
        BatchScript script = _batchScripts[index];
        _scriptText = script.Content ?? string.Empty;
        _fileName = script.FileName ?? string.Empty;
        _filePath = script.FilePath ?? string.Empty;
        _codeScroll = Vector2.zero;
    }

    private static string ResolveLayerFolder(string fileName)
    {
        if (fileName?.IndexOf("Data", StringComparison.OrdinalIgnoreCase) >= 0) return LayerFolders[0];
        if (fileName?.IndexOf("Msg", StringComparison.OrdinalIgnoreCase) >= 0) return LayerFolders[1];
        if (fileName?.IndexOf("Logic", StringComparison.OrdinalIgnoreCase) >= 0) return LayerFolders[2];
        return string.Empty;
    }

    private static string BuildFilePath(GeneratorModuleConfig config, string worldName,
        string folder, string fileName)
    {
        if (config == null) return string.Empty;
        string savePath = string.IsNullOrWhiteSpace(config.savePath) ? "HotScripts" : config.savePath.Trim();
        string safeWorld = worldName ?? string.Empty;
        string safeFolder = folder ?? string.Empty;
        string safeFile = fileName ?? string.Empty;
        return Path.GetFullPath(Path.Combine(Application.dataPath, savePath, safeWorld, safeFolder, safeFile));
    }

    public void CreateScripts(bool overwriteConfirmed = false)
    {
        if (_batchScripts != null)
        {
            CreateBatchScripts(overwriteConfirmed);
            return;
        }

        if (string.IsNullOrWhiteSpace(_filePath))
        {
            if (!_isAutoGenerator)
                EditorUtility.DisplayDialog("无法生成", "请先选择目标世界，生成路径不能为空。", "确定");
            return;
        }

        string assetsRoot = Path.GetFullPath(Application.dataPath);
        string fullPath = Path.GetFullPath(_filePath);
        if (!fullPath.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError($"[ZMWorld] 拒绝在 Assets 目录外生成脚本：{fullPath}");
            if (!_isAutoGenerator)
                EditorUtility.DisplayDialog("路径不可用", "脚本只能生成到 Assets 目录内。", "确定");
            return;
        }

        if (!_isAutoGenerator && !overwriteConfirmed && File.Exists(fullPath))
        {
            ZMWorldMessageWindow.ShowOverwriteConfirmation(this, fullPath,
                () => CreateScripts(true));
            return;
        }

        try
        {
            string directory = Path.GetDirectoryName(fullPath);
            if (string.IsNullOrEmpty(directory))
                throw new InvalidOperationException("脚本生成目录为空。");
            Directory.CreateDirectory(directory);
            File.WriteAllText(fullPath, _scriptText ?? string.Empty);
            if (!_isAutoGenerator)
                ZMWorldGenerationHistory.Add("生成分层脚本", _fileName, true);
            AssetDatabase.Refresh();
            Debug.Log($"[ZMWorld] 脚本生成完成：{fullPath}");
            _scriptText = string.Empty;
            if (_isAutoGenerator)
            {
                Close();
                return;
            }
            ZMWorldMessageWindow.ShowSuccess(this, "脚本生成成功",
                "代码已写入目标世界，可以继续进行开发。", fullPath);
            Close();
        }
        catch (Exception exception)
        {
            if (!_isAutoGenerator)
                ZMWorldGenerationHistory.Add("生成分层脚本", _fileName, false);
            Debug.LogException(exception);
            if (!_isAutoGenerator)
                EditorUtility.DisplayDialog("生成失败", exception.Message, "确定");
        }
    }

    private void CreateBatchScripts(bool overwriteConfirmed)
    {
        SaveCurrentBatchPreview();
        if (_batchScripts == null || _batchScripts.Length == 0 ||
            _batchScripts.Any(script => string.IsNullOrWhiteSpace(script.FilePath)))
        {
            EditorUtility.DisplayDialog("无法生成", "请先选择目标世界，生成路径不能为空。", "确定");
            return;
        }

        BatchScript[] existingScripts = _batchScripts.Where(script => File.Exists(script.FilePath)).ToArray();
        if (!overwriteConfirmed && existingScripts.Length > 0)
        {
            string existingFiles = string.Join("\n", existingScripts.Select(script => script.FileName));
            ZMWorldMessageWindow.ShowOverwriteConfirmation(this, existingFiles,
                () => CreateBatchScripts(true));
            return;
        }

        try
        {
            string assetsRoot = Path.GetFullPath(Application.dataPath);
            foreach (BatchScript script in _batchScripts)
            {
                string fullPath = Path.GetFullPath(script.FilePath);
                if (!fullPath.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"脚本只能生成到 Assets 目录内：{script.FileName}");
                script.FilePath = fullPath;
            }

            foreach (BatchScript script in _batchScripts)
            {
                string directory = Path.GetDirectoryName(script.FilePath);
                if (string.IsNullOrEmpty(directory))
                    throw new InvalidOperationException($"脚本 {script.FileName} 的生成目录为空。");
                Directory.CreateDirectory(directory);
                File.WriteAllText(script.FilePath, script.Content ?? string.Empty);
            }
            ZMWorldGenerationHistory.Add("生成所有分层脚本",
                string.Join("、", _batchScripts.Select(script => script.FileName)), true);
            AssetDatabase.Refresh();
            string layerDirectory = Path.GetDirectoryName(_batchScripts[0].FilePath);
            string targetDirectory = string.IsNullOrEmpty(layerDirectory)
                ? Application.dataPath
                : Directory.GetParent(layerDirectory)?.FullName ?? layerDirectory;
            Debug.Log($"[ZMWorld] 三层脚本生成完成：{targetDirectory}");
            ZMWorldMessageWindow.ShowSuccess(this, "所有层生成成功",
                "数据层、消息层和逻辑层脚本均已写入目标世界。", targetDirectory);
            Close();
        }
        catch (Exception exception)
        {
            ZMWorldGenerationHistory.Add("生成所有分层脚本",
                string.Join("、", _batchScripts.Select(script => script.FileName)), false);
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("生成失败", exception.Message, "确定");
        }
    }

    private static int CountLines(string value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        int count = 1;
        for (int i = 0; i < value.Length; i++)
            if (value[i] == '\n') count++;
        return count;
    }
}
#endif
