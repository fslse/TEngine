// GeneratorModuleConfig.cs
using UnityEngine;

[CreateAssetMenu(fileName = "GeneratorModuleConfig", menuName = "ScriptableObjects/GeneratorModuleConfig", order = 1)]
public class GeneratorModuleConfig : ScriptableObject
{

    public string savePath ="HotScripts";

    [System.Serializable]
    public class ModuleInfo
    {
        public string moduleName;
        public string moduleNamespace;
    }

    public ModuleInfo[] modules;
    
    public void GetNameSpaceByWorldName(string moduleName, out string nameSpace)
    {
        nameSpace = null;
        if (modules == null || string.IsNullOrWhiteSpace(moduleName))
            return;
        foreach (var module in modules)
        {
            if (module != null && module.moduleName == moduleName)
            {
                nameSpace = module.moduleNamespace;
                return;
            }
        }
    }
}
