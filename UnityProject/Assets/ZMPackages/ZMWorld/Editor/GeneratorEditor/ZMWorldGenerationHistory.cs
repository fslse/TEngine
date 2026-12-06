#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 保存当前 Unity Editor 会话内的生成记录。
/// 使用 SessionState 跨越脚本域重载，关闭编辑器后由 Unity 自动清理。
/// </summary>
internal static class ZMWorldGenerationHistory
{
    [Serializable]
    internal sealed class Entry
    {
        public long timeTicks;
        public string operation;
        public string target;
        public bool success;

        internal DateTime Time => new DateTime(timeTicks);
    }

    [Serializable]
    private sealed class Storage
    {
        public List<Entry> entries = new();
    }

    private const string SessionKey = "ZMWorld.GenerationHistory.V1";
    private static readonly Storage Current = Load();

    internal static IReadOnlyList<Entry> Entries => Current.entries;

    internal static void Add(string operation, string target, bool success)
    {
        Current.entries.Add(new Entry
        {
            timeTicks = DateTime.Now.Ticks,
            operation = operation ?? string.Empty,
            target = target ?? string.Empty,
            success = success
        });
        Save();
    }

    internal static void Clear()
    {
        Current.entries.Clear();
        Save();
    }

    private static Storage Load()
    {
        string json = SessionState.GetString(SessionKey, string.Empty);
        if (string.IsNullOrEmpty(json)) return new Storage();
        try
        {
            Storage storage = JsonUtility.FromJson<Storage>(json);
            storage ??= new Storage();
            storage.entries ??= new List<Entry>();
            return storage;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"[ZMWorld] 生成记录读取失败，将使用空记录：{exception.Message}");
            return new Storage();
        }
    }

    private static void Save()
    {
        SessionState.SetString(SessionKey, JsonUtility.ToJson(Current));
    }
}
#endif
