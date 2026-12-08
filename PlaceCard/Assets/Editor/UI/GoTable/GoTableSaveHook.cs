using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Prefab Mode 保存前自动刷新 GoTable，并在保存后自动重写对应的 Lua 文件。
///
/// 时序：
///   1. PrefabStage.prefabSaving（写盘前）：刷新 items，刷新结果随本次保存写入预制体；
///   2. PrefabStage.prefabSaved（写盘后）：用刷新后的 items 重新生成 Lua 文件。
/// 把 Lua 生成放到 prefabSaved，避免在保存预制体的过程中写资产/触发导入。
///
/// Prefab Mode 的 Auto Save 和 Ctrl+S 都会走这两个事件。
/// 只覆盖 Prefab Mode；普通场景对象和场景实例不支持。
/// 嵌套预制体约定不做任何修改：外层保存时直接跳过嵌套预制体里的 GoTable。
/// </summary>
[InitializeOnLoad]
internal static class GoTableSaveHook
{
    private static bool refreshing;
    private static bool updatingLua;

    private static GameObject pendingRoot;
    private static readonly List<GoTable> pendingTables = new List<GoTable>();

    /// <summary>
    /// 注册 PrefabStage 的保存事件。
    /// </summary>
    static GoTableSaveHook()
    {
        // 静态事件在域重载后会清空，这里重新挂一次；先减后加避免重复。
        PrefabStage.prefabSaving -= OnPrefabSaving;
        PrefabStage.prefabSaving += OnPrefabSaving;
        PrefabStage.prefabSaved -= OnPrefabSaved;
        PrefabStage.prefabSaved += OnPrefabSaved;
    }

    /// <summary>
    /// Prefab 写盘前刷新当前 prefab 自己的 GoTable（跳过嵌套预制体）。
    /// </summary>
    /// <param name="prefabRoot">当前保存的 prefab 根节点。</param>
    private static void OnPrefabSaving(GameObject prefabRoot)
    {
        if (refreshing || prefabRoot == null) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        refreshing = true;
        pendingRoot = null;
        pendingTables.Clear();

        try
        {
            var processed = new HashSet<int>();
            int refreshed = 0;
            int guard = 0;

            // 刷新过程中可能给 @ 节点自动补 GoTable，循环到没有新表为止。
            while (guard++ < 32)
            {
                // 包含根节点：页面预制体根通常叫 UIHome，本身也挂 GoTable。
                GoTable[] tables = prefabRoot.GetComponentsInChildren<GoTable>(true);
                bool foundNew = false;

                for (int i = 0; i < tables.Length; i++)
                {
                    GoTable table = tables[i];
                    if (table == null) continue;
                    if (!processed.Add(table.GetInstanceID())) continue;

                    foundNew = true;

                    if (!table.AutoRefreshOnSave) continue;

                    // 嵌套预制体约定不做任何修改：外层保存时直接跳过。
                    if (GoTableEditor.IsNestedPrefabTable(table)) continue;

                    table.Refresh(false, GoTableEditor.IsNestedPrefabRoot);
                    refreshed++;

                    // 有错误时只刷新、不自动写 Lua，避免把坏表写进文件。
                    if (table.AutoGenerateLuaOnSave && table.LastErrors.Count == 0)
                        pendingTables.Add(table);
                }

                if (!foundNew) break;
            }

            if (pendingTables.Count > 0)
                pendingRoot = prefabRoot;

            if (refreshed > 0)
            {
                Debug.Log("GoTable: Prefab 保存前自动刷新 " + refreshed +
                          " 个 GoTable，保存后更新 " + pendingTables.Count +
                          " 个 Lua 文件（" + prefabRoot.name + "）", prefabRoot);
            }
        }
        catch (Exception exception)
        {
            pendingRoot = null;
            pendingTables.Clear();
            Debug.LogError("GoTable: Prefab 保存前自动刷新失败：" + exception, prefabRoot);
        }
        finally
        {
            refreshing = false;
        }
    }

    /// <summary>
    /// Prefab 写盘后，用刷新后的 items 更新对应的 Lua 文件。
    /// </summary>
    /// <param name="prefabRoot">刚刚保存完成的 prefab 根节点。</param>
    private static void OnPrefabSaved(GameObject prefabRoot)
    {
        if (updatingLua) return;
        if (pendingRoot == null || pendingRoot != prefabRoot)
        {
            pendingRoot = null;
            pendingTables.Clear();
            return;
        }

        if (pendingTables.Count == 0)
        {
            pendingRoot = null;
            return;
        }

        var tables = new List<GoTable>(pendingTables);
        pendingRoot = null;
        pendingTables.Clear();

        updatingLua = true;
        try
        {
            List<GoTableLuaGenerator.Result> results = GoTableLuaGenerator.GenerateAll(tables);

            int changed = 0;
            int unchanged = 0;
            int failed = 0;

            for (int i = 0; i < results.Count; i++)
            {
                GoTableLuaGenerator.Result result = results[i];
                if (!result.Success) failed++;
                else if (result.Changed) changed++;
                else unchanged++;
            }

            if (failed > 0)
            {
                Debug.LogError("GoTable: Prefab 保存后自动更新 Lua 失败 " + failed +
                               " 个（更新 " + changed + "，未变化 " + unchanged + "）", prefabRoot);
            }
            else if (changed > 0)
            {
                Debug.Log("GoTable: Prefab 保存后自动更新 Lua 文件 " + changed +
                          " 个（未变化 " + unchanged + "）", prefabRoot);
            }
        }
        catch (Exception exception)
        {
            Debug.LogError("GoTable: Prefab 保存后自动更新 Lua 失败：" + exception, prefabRoot);
        }
        finally
        {
            updatingLua = false;
        }
    }
}
