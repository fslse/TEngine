using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public class GeneratorMsgCtrl
{

    [MenuItem("GameObject/生成网络层脚本(Shift+N) #N", false, 0)]
    public static void GeneratorMsgController()
    {
        var gameObject = Selection.activeObject;

        if (!gameObject)
        {
            Debug.LogWarning("需要选择 GameObject");
            return;
        }
 
        string msgName = gameObject.name.Replace("Window", "")+ "MsgMgr";
        string viewStr = GeneratorMsgScripts(msgName);
        GeneratorModuleWindow.ShowWindow(viewStr, msgName + ".cs");
    }

     
    public static void AutoGeneratorMsgScripts(string worldName, string scriptsName,string nameSpace="YourGame.None", bool isAutoGenerator=false)
    {
        string viewStr = GeneratorMsgScripts(scriptsName,nameSpace);
        GeneratorModuleWindow.ShowWindow(viewStr, scriptsName + ".cs",worldName,isAutoGenerator,"MsgLayer");
    }
    public static string GeneratorMsgScripts(string scriptsName,string nameSpace="YourGame.None")
    {
        string nameSpaceName=nameSpace;
        StringBuilder sb = new StringBuilder();
        //var writer = File.CreateText(scriptFile);
        sb.AppendLine("/*--------------------------------------------------------------------------------------");
        sb.AppendLine("* Title: 网络消息层脚本自动生成工具");
        sb.AppendLine("* Author: ZM");
        sb.AppendLine("* Date:" + System.DateTime.Now);
        sb.AppendLine("* Description:网络消息层,主要负责游戏网络消息的收发");
        sb.AppendLine("* Modify:");
        sb.AppendLine("* 注意:以下文件为自动生成，强制再次生成将会覆盖");
        sb.AppendLine("----------------------------------------------------------------------------------------*/");


        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine($"namespace {nameSpaceName}");
            sb.AppendLine("{");
        }

        string classIndent = string.IsNullOrEmpty(nameSpaceName) ? string.Empty : "    ";
        string memberIndent = classIndent + "    ";
        sb.AppendLine($"{classIndent}public class {scriptsName} : IMsgBehaviour");
        sb.AppendLine($"{classIndent}{{");
        sb.AppendLine($"{memberIndent}public void OnCreate()");
        sb.AppendLine($"{memberIndent}{{");
        sb.AppendLine($"{memberIndent}}}");
        sb.AppendLine();
        sb.AppendLine($"{memberIndent}public void OnDestroy()");
        sb.AppendLine($"{memberIndent}{{");
        sb.AppendLine($"{memberIndent}}}");
        sb.AppendLine($"{classIndent}}}");

        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine("}");
        }
        return sb.ToString();

    }
}
 
