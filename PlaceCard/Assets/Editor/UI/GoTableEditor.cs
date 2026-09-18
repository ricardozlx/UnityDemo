using UnityEditor;
using UnityEngine;

/// <summary>
/// GoTable 编辑器入口。
/// 注意：嵌套的 @ 节点拥有自己的 GoTable，Refresh/Generate 需覆盖层级内所有 GoTable
/// （父表的扫描在 @ 节点处停止下钻），GetComponentsInChildren(true) 正好覆盖。
/// </summary>
public static class GoTableEditor
{
    [MenuItem("Tools/GoTable/Refresh All On Selected")]
    static void RefreshAllOnSelected()
    {
        foreach (var go in Selection.gameObjects)
        {
            foreach (var t in go.GetComponentsInChildren<GoTable>(true))
            {
                t.Refresh();
            }
        }
        Debug.Log("GoTable: Refresh done");
    }

    [MenuItem("Tools/GoTable/Generate Selected")]
    static void GenerateSelected()
    {
        foreach (var go in Selection.gameObjects)
        {
            foreach (var t in go.GetComponentsInChildren<GoTable>(true))
            {
                GoTableLuaGenerator.Generate(t);
            }
        }
    }
}
