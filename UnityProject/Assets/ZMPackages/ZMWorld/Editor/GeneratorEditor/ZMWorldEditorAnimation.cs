#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// ZMWorld 编辑器的轻量补间服务。
/// 参数与 ZMAsset 的导航动画保持一致，但不建立跨程序集依赖。
/// </summary>
internal static class ZMWorldEditorAnimation
{
    private sealed class State
    {
        internal float Value;
        internal float From;
        internal float Target;
        internal float Duration;
        internal double StartedAt;
    }

    private static readonly Dictionary<string, State> States = new();

    internal static float Tween(string key, float target, float duration)
    {
        double now = EditorApplication.timeSinceStartup;
        if (!States.TryGetValue(key, out State state))
        {
            state = new State
            {
                Value = target, From = target, Target = target,
                Duration = duration, StartedAt = now
            };
            States.Add(key, state);
            return target;
        }

        Update(state, now);
        if (!Mathf.Approximately(state.Target, target))
        {
            state.From = state.Value;
            state.Target = target;
            state.Duration = Mathf.Max(.01f, duration);
            state.StartedAt = now;
        }
        Update(state, now);
        if (!Mathf.Approximately(state.Value, state.Target))
            EditorWindow.focusedWindow?.Repaint();
        return state.Value;
    }

    internal static void Restart(string key, float duration)
    {
        States[key] = new State
        {
            Value = 0f, From = 0f, Target = 1f,
            Duration = Mathf.Max(.01f, duration),
            StartedAt = EditorApplication.timeSinceStartup
        };
        EditorWindow.focusedWindow?.Repaint();
    }

    private static void Update(State state, double now)
    {
        float normalized = Mathf.Clamp01((float)(now - state.StartedAt) / state.Duration);
        float eased = normalized * normalized * (3f - 2f * normalized);
        state.Value = Mathf.LerpUnclamped(state.From, state.Target, eased);
        if (normalized >= 1f) state.Value = state.Target;
    }
}
#endif
