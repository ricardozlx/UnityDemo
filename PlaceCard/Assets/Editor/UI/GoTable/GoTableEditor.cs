using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// GoTable 编辑器入口：菜单、批量刷新/生成、脏标记。
///
/// 约定：
///   1. GoTable 只挂在预制体资产上；不支持普通场景对象和场景实例。
///   2. 预制体可以嵌套别的预制体，但嵌套预制体约定不做任何修改：
///      不扫描其内部、不自动补 GoTable、不刷新、不生成 Lua。
///   3. 编辑入口是 Prefab Mode；保存自动刷新 / 更新 Lua 由 GoTableSaveHook 处理。
/// </summary>
public static class GoTableEditor
{
    /// <summary>
    /// 菜单：刷新选中预制体资产层级内的所有 GoTable。
    /// </summary>
    [MenuItem("Tools/GoTable/刷新选中 (Refresh Selected)", false, 10)]
    private static void RefreshSelected()
    {
        List<GoTable> tables = CollectSelectedTables();
        if (tables.Count == 0)
        {
            Debug.LogWarning("GoTable: 请选中预制体资产（Prefab Mode 或 Project 里的 prefab）；不支持场景对象/场景实例");
            return;
        }

        RefreshTables(tables);
        Debug.Log("GoTable: 已刷新 " + tables.Count + " 个 GoTable");
    }

    /// <summary>
    /// 菜单：刷新并生成选中预制体资产层级内的所有 GoTable。
    /// </summary>
    [MenuItem("Tools/GoTable/生成选中 (Generate Selected)", false, 11)]
    private static void GenerateSelected()
    {
        List<GoTable> tables = CollectSelectedTables();
        if (tables.Count == 0)
        {
            Debug.LogWarning("GoTable: 请选中预制体资产（Prefab Mode 或 Project 里的 prefab）；不支持场景对象/场景实例");
            return;
        }

        // 生成前先刷新，保证 Lua 表一定对应当前预制体
        GenerateTablesWithLog(tables, true);
    }

    /// <summary>
    /// 菜单：只读检查选中预制体资产层级内的所有 GoTable。
    /// </summary>
    [MenuItem("Tools/GoTable/检查选中 (Validate Selected)", false, 13)]
    private static void ValidateSelected()
    {
        List<GoTable> tables = CollectSelectedTables();
        if (tables.Count == 0)
        {
            Debug.LogWarning("GoTable: 请选中预制体资产（Prefab Mode 或 Project 里的 prefab）；不支持场景对象/场景实例");
            return;
        }

        int errors = 0;
        int warnings = 0;
        for (int i = 0; i < tables.Count; i++)
        {
            GoTable table = tables[i];
            GoTableScanResult scan = table.Scan(false, IsNestedPrefabRoot);

            for (int j = 0; j < scan.Errors.Count; j++)
            {
                errors++;
                Debug.LogError("[GoTable:" + table.name + "] " + scan.Errors[j], table);
            }
            for (int j = 0; j < scan.Warnings.Count; j++)
            {
                warnings++;
                Debug.LogWarning("[GoTable:" + table.name + "] " + scan.Warnings[j], table);
            }

            Debug.Log("GoTable: " + table.name + " -> " + GoTableUtility.GetTableName(table) +
                      "，节点 " + scan.Items.Count + " 个（@ 边界 " + scan.BoundaryCount + " 个）", table);
        }

        Debug.Log("GoTable: 检查完成，错误 " + errors + "，警告 " + warnings);
    }

    // =====================================================================
    // 公用方法（Inspector 也调用）
    // =====================================================================

    /// <summary>
    /// 收集选中节点（含自身）层级内所有属于当前预制体资产的 GoTable，去重并跳过嵌套预制体。
    /// </summary>
    /// <returns>符合条件的 GoTable 列表。</returns>
    internal static List<GoTable> CollectSelectedTables()
    {
        var tables = new List<GoTable>();
        var seen = new HashSet<int>();

        GameObject[] selected = Selection.gameObjects;
        for (int i = 0; i < selected.Length; i++)
        {
            GameObject go = selected[i];
            if (go == null) continue;

            GoTable[] found = go.GetComponentsInChildren<GoTable>(true);
            for (int j = 0; j < found.Length; j++)
            {
                GoTable table = found[j];
                if (table == null) continue;
                if (!IsPrefabAssetTable(table)) continue;
                if (IsNestedPrefabTable(table)) continue;
                if (!seen.Add(table.GetInstanceID())) continue;
                tables.Add(table);
            }
        }

        return tables;
    }

    /// <summary>
    /// 批量刷新 GoTable，使用一个 Undo 组和进度条。
    /// </summary>
    /// <param name="tables">要刷新的 GoTable 列表。</param>
    internal static void RefreshTables(IList<GoTable> tables)
    {
        if (tables == null || tables.Count == 0) return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("刷新 GoTable");

        try
        {
            for (int i = 0; i < tables.Count; i++)
            {
                GoTable table = tables[i];
                if (table == null) continue;

                EditorUtility.DisplayProgressBar("GoTable", "刷新 " + table.name, (float)i / tables.Count);
                RefreshTable(table);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            Undo.CollapseUndoOperations(group);
        }
    }

    /// <summary>
    /// 刷新单个 GoTable，并记录 Undo、标脏。
    /// </summary>
    /// <param name="table">要刷新的 GoTable。</param>
    internal static void RefreshTable(GoTable table)
    {
        if (table == null) return;
        if (!IsPrefabAssetTable(table) || IsNestedPrefabTable(table)) return;

        Undo.RecordObject(table, "刷新 GoTable");
        table.Refresh(true, IsNestedPrefabRoot);
        MarkDirty(table);
    }

    /// <summary>
    /// 批量生成 Lua 文件，可选择先生成前刷新。
    /// </summary>
    /// <param name="tables">要生成的 GoTable 列表。</param>
    /// <param name="refreshFirst">是否在生成前先刷新 GoTable。</param>
    /// <returns>每个 GoTable 的生成结果。</returns>
    internal static List<GoTableLuaGenerator.Result> GenerateTables(IList<GoTable> tables, bool refreshFirst)
    {
        if (refreshFirst)
            RefreshTables(tables);

        return GoTableLuaGenerator.GenerateAll(tables);
    }

    /// <summary>
    /// 生成并输出汇总日志；成功时把最后一个文件 Ping 出来。
    /// </summary>
    /// <param name="tables">要生成的 GoTable 列表。</param>
    /// <param name="refreshFirst">是否在生成前先刷新 GoTable。</param>
    /// <returns>每个 GoTable 的生成结果。</returns>
    internal static List<GoTableLuaGenerator.Result> GenerateTablesWithLog(IList<GoTable> tables, bool refreshFirst)
    {
        List<GoTableLuaGenerator.Result> results = GenerateTables(tables, refreshFirst);

        int changed = 0;
        int unchanged = 0;
        int failed = 0;
        string lastPath = null;

        for (int i = 0; i < results.Count; i++)
        {
            GoTableLuaGenerator.Result result = results[i];
            if (!result.Success)
            {
                failed++;
                Debug.LogError("GoTable: 生成失败 " +
                               (result.Table != null ? result.Table.name : "?") + "：" + result.Message,
                               result.Table);
                continue;
            }

            lastPath = result.Path;
            if (result.Changed)
            {
                changed++;
                Debug.Log("GoTable: 已生成 " + result.Path);
            }
            else
            {
                unchanged++;
            }
        }

        if (!string.IsNullOrEmpty(lastPath))
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(lastPath);
            if (asset != null) EditorGUIUtility.PingObject(asset);
        }

        if (failed > 0)
            Debug.LogError("GoTable: 生成结束：更新 " + changed + "，未变化 " + unchanged +
                           "，失败 " + failed + "，详见上方日志");
        else
            Debug.Log("GoTable: 生成完成：更新 " + changed + "，未变化 " + unchanged);

        return results;
    }

    /// <summary>
    /// 只处理预制体资产（Prefab Mode 或 Project 里的 prefab）。
    /// </summary>
    /// <param name="table">要判断的 GoTable。</param>
    /// <returns>属于预制体资产返回 true。</returns>
    internal static bool IsPrefabAssetTable(GoTable table)
    {
        if (table == null) return false;
        if (PrefabStageUtility.GetPrefabStage(table.gameObject) != null) return true;
        return EditorUtility.IsPersistent(table);
    }

    /// <summary>
    /// 嵌套预制体里的 GoTable：约定不修改，编辑器操作直接跳过。
    /// </summary>
    /// <param name="table">要判断的 GoTable。</param>
    /// <returns>位于嵌套预制体实例里返回 true。</returns>
    internal static bool IsNestedPrefabTable(GoTable table)
    {
        if (table == null) return false;

        GameObject go = table.gameObject;
        if (!PrefabUtility.IsPartOfPrefabInstance(go)) return false;

        PrefabStage stage = PrefabStageUtility.GetPrefabStage(go);
        GameObject stageRoot = stage != null ? stage.prefabContentsRoot : null;
        GameObject nearest = PrefabUtility.GetNearestPrefabInstanceRoot(go);
        return nearest != null && nearest != stageRoot;
    }

    /// <summary>
    /// 给 GoTable.Scan/Refresh 用的谓词：嵌套预制体实例根。
    /// </summary>
    /// <param name="node">要判断的节点。</param>
    /// <returns>是嵌套预制体实例根返回 true。</returns>
    internal static bool IsNestedPrefabRoot(Transform node)
    {
        if (node == null) return false;

        GameObject go = node.gameObject;
        if (!PrefabUtility.IsPartOfPrefabInstance(go)) return false;
        return PrefabUtility.GetNearestPrefabInstanceRoot(go) == go;
    }

    /// <summary>
    /// 把改动写回 Prefab Mode 的预览场景；Project 里的 prefab 资产靠 SetDirty。
    /// 约定不支持普通场景对象和场景实例。
    /// </summary>
    /// <param name="table">已修改的 GoTable。</param>
    internal static void MarkDirty(GoTable table)
    {
        if (table == null) return;

        EditorUtility.SetDirty(table);

        PrefabStage stage = PrefabStageUtility.GetPrefabStage(table.gameObject);
        if (stage != null && stage.scene.IsValid())
            EditorSceneManager.MarkSceneDirty(stage.scene);
    }
}
