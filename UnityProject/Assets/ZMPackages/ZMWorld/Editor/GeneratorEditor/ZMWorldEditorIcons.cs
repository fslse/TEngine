#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>ZMWorld Editor 专用抗锯齿代码矢量图标库。</summary>
internal static class ZMWorldEditorIcons
{
    internal enum Icon { World, Workbench, Module, History, Message, Logic, Data, Folder, Settings, Success, Code, Lock, Book }

    internal static void Draw(Rect rect, Icon icon, Color color, float width = 1.7f)
    {
        if (Event.current.type != EventType.Repaint) return;
        Handles.BeginGUI();
        Color previous = Handles.color;
        Handles.color = color;
        switch (icon)
        {
            case Icon.World:
                Circle(rect.center, rect.width * .42f, width);
                DrawCube(new Rect(rect.x + rect.width * .22f, rect.y + rect.height * .22f, rect.width * .56f, rect.height * .56f), width);
                break;
            case Icon.Workbench:
                Line(width, P(rect, .18f, .76f), P(rect, .40f, .54f), P(rect, .62f, .70f), P(rect, .84f, .30f));
                Circle(P(rect, .40f, .54f), rect.width * .08f, width);
                break;
            case Icon.Module: DrawCube(rect, width); break;
            case Icon.History:
                Arc(rect.center, rect.width * .36f, 35, 330, width);
                Line(width, P(rect, .22f, .24f), P(rect, .16f, .43f), P(rect, .36f, .40f));
                Line(width, P(rect, .50f, .28f), P(rect, .50f, .52f), P(rect, .67f, .64f));
                break;
            case Icon.Message:
                Arc(P(rect, .48f, .46f), rect.width * .34f, 0, 360, width);
                Line(width, P(rect, .25f, .70f), P(rect, .19f, .88f), P(rect, .42f, .76f));
                break;
            case Icon.Logic:
                Circle(P(rect, .50f, .18f), rect.width * .08f, width);
                Circle(P(rect, .22f, .78f), rect.width * .08f, width);
                Circle(P(rect, .50f, .78f), rect.width * .08f, width);
                Circle(P(rect, .78f, .78f), rect.width * .08f, width);
                Line(width, P(rect, .50f, .27f), P(rect, .50f, .48f), P(rect, .22f, .48f), P(rect, .22f, .69f));
                Line(width, P(rect, .50f, .48f), P(rect, .50f, .69f));
                Line(width, P(rect, .50f, .48f), P(rect, .78f, .48f), P(rect, .78f, .69f));
                break;
            case Icon.Data:
                Ellipse(rect, .50f, .24f, .32f, .13f, width);
                Arc(P(rect, .50f, .48f), rect.width * .32f, 0, 180, width);
                Arc(P(rect, .50f, .72f), rect.width * .32f, 0, 180, width);
                Line(width, P(rect, .18f, .24f), P(rect, .18f, .72f));
                Line(width, P(rect, .82f, .24f), P(rect, .82f, .72f));
                break;
            case Icon.Folder:
                Line(width, P(rect, .12f, .30f), P(rect, .38f, .30f), P(rect, .46f, .20f),
                    P(rect, .88f, .20f), P(rect, .88f, .78f), P(rect, .12f, .78f), P(rect, .12f, .30f));
                break;
            case Icon.Settings:
                Circle(rect.center, rect.width * .16f, width);
                Circle(rect.center, rect.width * .31f, width);
                Line(width, P(rect, .50f, .08f), P(rect, .50f, .19f));
                Line(width, P(rect, .50f, .81f), P(rect, .50f, .92f));
                Line(width, P(rect, .08f, .50f), P(rect, .19f, .50f));
                Line(width, P(rect, .81f, .50f), P(rect, .92f, .50f));
                break;
            case Icon.Success:
                Circle(rect.center, rect.width * .40f, width);
                Line(width, P(rect, .27f, .51f), P(rect, .44f, .67f), P(rect, .74f, .34f));
                break;
            case Icon.Code:
                Line(width, P(rect, .38f, .25f), P(rect, .18f, .50f), P(rect, .38f, .75f));
                Line(width, P(rect, .62f, .25f), P(rect, .82f, .50f), P(rect, .62f, .75f));
                break;
            case Icon.Lock:
                Arc(P(rect, .50f, .40f), rect.width * .23f, 180, 360, width);
                Line(width, P(rect, .27f, .40f), P(rect, .27f, .56f));
                Line(width, P(rect, .73f, .40f), P(rect, .73f, .56f));
                Line(width, P(rect, .20f, .52f), P(rect, .80f, .52f),
                    P(rect, .80f, .86f), P(rect, .20f, .86f), P(rect, .20f, .52f));
                break;
            case Icon.Book:
                Line(width, P(rect, .12f, .18f), P(rect, .42f, .18f), P(rect, .50f, .27f),
                    P(rect, .58f, .18f), P(rect, .88f, .18f), P(rect, .88f, .82f),
                    P(rect, .58f, .82f), P(rect, .50f, .89f));
                Line(width, P(rect, .50f, .27f), P(rect, .50f, .89f),
                    P(rect, .42f, .82f), P(rect, .12f, .82f), P(rect, .12f, .18f));
                Line(width, P(rect, .22f, .36f), P(rect, .39f, .36f));
                Line(width, P(rect, .61f, .36f), P(rect, .78f, .36f));
                break;
        }
        Handles.color = previous;
        Handles.EndGUI();
    }

    private static void DrawCube(Rect r, float width)
    {
        Line(width, P(r, .50f, .08f), P(r, .86f, .28f), P(r, .50f, .48f), P(r, .14f, .28f), P(r, .50f, .08f));
        Line(width, P(r, .14f, .28f), P(r, .14f, .62f), P(r, .50f, .82f), P(r, .86f, .62f), P(r, .86f, .28f));
        Line(width, P(r, .50f, .48f), P(r, .50f, .82f));
    }

    private static void Circle(Vector2 center, float radius, float width) => Arc(center, radius, 0, 360, width);
    private static void Arc(Vector2 center, float radius, float start, float end, float width)
    {
        const int count = 28;
        var points = new Vector3[count + 1];
        for (int i = 0; i <= count; i++)
        {
            float angle = Mathf.Lerp(start, end, i / (float)count) * Mathf.Deg2Rad;
            points[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
        Handles.DrawAAPolyLine(width, points);
    }

    private static void Ellipse(Rect rect, float x, float y, float rx, float ry, float width)
    {
        const int count = 24;
        var points = new Vector3[count + 1];
        for (int i = 0; i <= count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            points[i] = new Vector2(rect.x + rect.width * (x + Mathf.Cos(angle) * rx),
                rect.y + rect.height * (y + Mathf.Sin(angle) * ry));
        }
        Handles.DrawAAPolyLine(width, points);
    }

    private static void Line(float width, params Vector2[] points)
    {
        var values = new Vector3[points.Length];
        for (int i = 0; i < points.Length; i++) values[i] = points[i];
        Handles.DrawAAPolyLine(width, values);
    }

    private static Vector2 P(Rect rect, float x, float y) => new Vector2(rect.x + rect.width * x, rect.y + rect.height * y);
}
#endif
