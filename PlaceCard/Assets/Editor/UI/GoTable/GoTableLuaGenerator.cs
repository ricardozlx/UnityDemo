using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 把 GoTable 的节点绑定生成成一份 EmmyLua 注解表，供 Lua 侧补全使用。
///
/// 生成的文件只包含：
///   - ---@class + ---@field：让 IDE 知道每个字段是什么 UGUI 组件；
///   - 一个静态 Get(target) 方法：返回类型明确，调用处无需再手写 ---@type。
/// 运行时组件表仍然由 Lua 的 GetGoTable 在运行时从 GoTable.Items 构建。
/// </summary>
public static class GoTableLuaGenerator
{
    /// <summary>Lua 输出目录（相对于项目根目录）。</summary>
    public const string OutputFolder = "Assets/LuaScripts/UI/GoTable";

    private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

    public sealed class Result
    {
        public GoTable Table;
        public string Path;
        public bool Changed;
        public bool Success;
        public string Message;
    }

    /// <summary>
    /// 生成单个 GoTable 的 Lua 文件。
    /// </summary>
    /// <param name="table">要生成的 GoTable。</param>
    /// <returns>生成结果。</returns>
    public static Result Generate(GoTable table)
    {
        var result = new Result { Table = table };
        if (table == null)
        {
            result.Message = "GoTable 为空";
            return result;
        }

        string tableName = GoTableUtility.GetTableName(table);
        result.Path = GetOutputPath(tableName);

        try
        {
            EnsureFolder(OutputFolder);

            string content = BuildContent(table, tableName);
            string fullPath = Path.GetFullPath(result.Path);
            WarnIfSourceChanged(result.Path, fullPath, table, tableName);

            if (File.Exists(fullPath) &&
                string.Equals(File.ReadAllText(fullPath, Encoding.UTF8), content, StringComparison.Ordinal))
            {
                result.Success = true;
                result.Changed = false;
                result.Message = "内容未变化，跳过写入";
                return result;
            }

            File.WriteAllText(fullPath, content, Utf8NoBom);
            AssetDatabase.ImportAsset(result.Path, ImportAssetOptions.ForceUpdate);

            result.Success = true;
            result.Changed = true;
            result.Message = "已生成";
        }
        catch (Exception exception)
        {
            result.Message = exception.Message;
            Debug.LogError("[GoTableLuaGenerator] 生成 '" + tableName + "' 失败：" + exception, table);
        }

        return result;
    }

    /// <summary>
    /// 批量生成。会先检查表名冲突（Lua 的 CustomLoader 只按文件名取模块，
    /// 同名文件必然会互相覆盖，所以这里直接拒绝）。
    /// </summary>
    /// <param name="tables">要生成的 GoTable 列表。</param>
    /// <returns>每个 GoTable 的生成结果。</returns>
    public static List<Result> GenerateAll(IList<GoTable> tables)
    {
        var results = new List<Result>();
        if (tables == null || tables.Count == 0) return results;

        var names = new Dictionary<string, GoTable>(StringComparer.Ordinal);
        for (int i = 0; i < tables.Count; i++)
        {
            GoTable table = tables[i];
            if (table == null) continue;

            string tableName = GoTableUtility.GetTableName(table);
            if (names.TryGetValue(tableName, out GoTable existing) && existing != table)
            {
                results.Add(new Result
                {
                    Table = table,
                    Success = false,
                    Message = "表名冲突：'" + tableName + "' 已被节点 '" + existing.name + "' 使用",
                });
                Debug.LogError("[GoTableLuaGenerator] " + results[results.Count - 1].Message, table);
                continue;
            }

            names[tableName] = table;
            results.Add(Generate(table));
        }
        return results;
    }

    /// <summary>
    /// 获取 GoTable 对应的 Lua 输出路径。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <returns>相对项目根目录的 .lua 路径。</returns>
    public static string GetOutputPath(GoTable table)
    {
        return GetOutputPath(GoTableUtility.GetTableName(table));
    }

    /// <summary>
    /// 获取指定表名的 Lua 输出路径。
    /// </summary>
    /// <param name="tableName">Lua 表名。</param>
    /// <returns>相对项目根目录的 .lua 路径。</returns>
    public static string GetOutputPath(string tableName)
    {
        return OutputFolder + "/" + tableName + ".lua";
    }

    /// <summary>
    /// 构建 Lua 文件内容。公开出来便于编辑器/测试做差异比较。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <param name="tableName">生成的 Lua 类名。</param>
    /// <returns>完整的 Lua 文件内容。</returns>
    public static string BuildContent(GoTable table, string tableName)
    {
        if (table == null) return string.Empty;
        return BuildContent(table.Items, tableName, GetSourcePath(table), table.gameObject.name);
    }

    /// <summary>
    /// 纯函数版本：不依赖 Unity 对象，便于单元测试/差异比较。
    /// </summary>
    /// <param name="items">绑定项列表。</param>
    /// <param name="tableName">生成的 Lua 类名。</param>
    /// <param name="sourcePath">源预制体路径，用于文件头注释。</param>
    /// <param name="rootName">根节点名，用于文件头注释。</param>
    /// <returns>完整的 Lua 文件内容。</returns>
    public static string BuildContent(IReadOnlyList<GoTableItem> items, string tableName,
        string sourcePath, string rootName)
    {
        if (items == null) items = new List<GoTableItem>();

        var builder = new StringBuilder(1024);

        builder.Append("-- 此文件由 GoTableLuaGenerator 自动生成，请勿手动修改。\n");
        if (!string.IsNullOrEmpty(sourcePath))
            builder.Append("-- 源: ").Append(SanitizeComment(sourcePath)).Append('\n');
        builder.Append("-- 根节点: ").Append(SanitizeComment(rootName ?? string.Empty)).Append('\n');
        builder.Append("-- 重新生成: 菜单 Tools/GoTable/生成选中\n\n");

        builder.Append("---@class ").Append(tableName).Append('\n');
        AppendFields(builder, items);
        builder.Append("local ").Append(tableName).Append(" = {}\n\n");

        AppendModuleFields(builder, tableName, items);
        AppendSourceComment(builder, items);
        builder.Append('\n');

        builder.Append("---获取该 GoTable 对应的运行时组件表\n");
        builder.Append("---@param target UnityEngine.Transform|UnityEngine.GameObject\n");
        builder.Append("---@return ").Append(tableName).Append('\n');
        builder.Append("function ").Append(tableName).Append(".Get(target)\n");
        builder.Append("    return GetGoTable(target)\n");
        builder.Append("end\n\n");

        builder.Append("return ").Append(tableName).Append('\n');
        return builder.ToString();
    }

    /// <summary>
    /// 追加 ---@field 字段注解，供 EmmyLua 给实例补全。
    /// </summary>
    /// <param name="builder">Lua 内容构建器。</param>
    /// <param name="items">绑定项列表。</param>
    private static void AppendFields(StringBuilder builder, IReadOnlyList<GoTableItem> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            GoTableItem item = items[i];
            if (item == null) continue;

            string typeName = string.IsNullOrEmpty(item.componentType) ? "any" : item.componentType;
            builder.Append("---@field ").Append(item.Key).Append(' ').Append(typeName).Append('\n');
        }
    }

    /// <summary>
    /// 生成「模块上的点字段」声明，例如 BagViewGoTable.text_title = nil。
    /// 组件本身是普通 Lua 字段，业务代码直接 view.text_title 访问；
    /// 这里的 nil 赋值不会产生运行时值，只是为了给 IDE 补全模块字段。
    /// </summary>
    /// <param name="builder">Lua 内容构建器。</param>
    /// <param name="tableName">生成的 Lua 类名。</param>
    /// <param name="items">绑定项列表。</param>
    private static void AppendModuleFields(StringBuilder builder, string tableName, IReadOnlyList<GoTableItem> items)
    {
        string firstKey = null;
        int count = 0;

        for (int i = 0; i < items.Count; i++)
        {
            GoTableItem item = items[i];
            if (item == null) continue;

            if (count == 0)
            {
                firstKey = item.Key;
                builder.Append("-- 组件字段直接用点访问（例如 view.").Append(firstKey).Append("），不是数组下标；\n");
                builder.Append("-- 下面的 nil 赋值只用于给 IDE 提供模块字段，真正的值来自 GetGoTable/Get 返回的表。\n");
            }

            string typeName = string.IsNullOrEmpty(item.componentType) ? "any" : item.componentType;
            builder.Append("---@type ").Append(typeName).Append('\n');
            builder.Append(tableName).Append('.').Append(item.Key).Append(" = nil\n");
            count++;
        }

        if (count > 0)
            builder.Append('\n');
    }

    /// <summary>
    /// 追加节点来源注释，便于在生成文件里对照 prefab 层级。
    /// </summary>
    /// <param name="builder">Lua 内容构建器。</param>
    /// <param name="items">绑定项列表。</param>
    private static void AppendSourceComment(StringBuilder builder, IReadOnlyList<GoTableItem> items)
    {
        builder.Append("-- 节点来源：\n");

        int count = 0;
        for (int i = 0; i < items.Count; i++)
        {
            GoTableItem item = items[i];
            if (item == null) continue;

            string path = string.IsNullOrEmpty(item.relativePath) ? "<自身>" : item.relativePath;
            string nodeName = item.target != null
                ? item.target.name
                : (item.prefix ?? "?") + "_" + item.typeAlias + "_" + item.fieldName;

            builder.Append("--   ")
                .Append(PadRight(item.Key, 24))
                .Append(" <- ")
                .Append(SanitizeComment(path));

            // 根节点自身也带 @ 前缀时不是「子表边界」，只有下钻遇到的 @ 才是
            if (item.prefix == GoTable.PrefixSubTable && !string.IsNullOrEmpty(item.relativePath))
                builder.Append("  [@ 子表边界，可用 GetGoTable 继续展开]");

            builder.Append("  (").Append(SanitizeComment(nodeName)).Append(")\n");
            count++;
        }

        if (count == 0)
            builder.Append("--   （空表：当前层级没有按约定命名的节点）\n");
    }

    /// <summary>
    /// 右侧补空格到指定宽度，用于对齐注释。
    /// </summary>
    /// <param name="value">原始字符串。</param>
    /// <param name="length">目标宽度。</param>
    /// <returns>补齐后的字符串。</returns>
    private static string PadRight(string value, int length)
    {
        if (value == null) value = string.Empty;
        return value.Length >= length ? value : value.PadRight(length);
    }

    /// <summary>
    /// 去掉注释文本里的换行，避免破坏 Lua 行注释。
    /// </summary>
    /// <param name="value">原始文本。</param>
    /// <returns>处理后的单行文本。</returns>
    private static string SanitizeComment(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Replace('\r', ' ').Replace('\n', ' ');
    }

    /// <summary>
    /// 输出目录是扁平结构、Lua 只按文件名取模块；如果同名文件已经由另一个预制体生成，
    /// 覆盖前给一条 warning，提醒开发者改「表名覆盖」，避免两个界面互相覆盖。
    /// </summary>
    /// <param name="assetPath">相对项目根目录的输出路径。</param>
    /// <param name="fullPath">输出文件的绝对路径。</param>
    /// <param name="table">本次要生成的 GoTable。</param>
    /// <param name="tableName">本次使用的表名。</param>
    private static void WarnIfSourceChanged(string assetPath, string fullPath, GoTable table, string tableName)
    {
        if (!File.Exists(fullPath)) return;

        string currentSource = GetSourcePath(table);
        if (string.IsNullOrEmpty(currentSource)) return;

        string existingSource = ReadSourceLine(fullPath);
        if (string.IsNullOrEmpty(existingSource)) return;
        if (string.Equals(existingSource, currentSource, StringComparison.OrdinalIgnoreCase)) return;

        Debug.LogWarning(
            "[GoTableLuaGenerator] 表名 '" + tableName + "' 已被另一个预制体使用：\n" +
            "  已有文件: " + assetPath + "\n" +
            "  已有来源: " + existingSource + "\n" +
            "  本次来源: " + currentSource + "\n" +
            "  如果确认要覆盖可以忽略；否则请修改 Inspector 的「表名覆盖」。", table);
    }

    /// <summary>
    /// 读取已有 Lua 文件头部的“源:”路径。
    /// </summary>
    /// <param name="fullPath">输出文件的绝对路径。</param>
    /// <returns>已有来源路径；读不到时返回 null。</returns>
    private static string ReadSourceLine(string fullPath)
    {
        try
        {
            using (var reader = new StreamReader(fullPath, Encoding.UTF8))
            {
                for (int i = 0; i < 10; i++)
                {
                    string line = reader.ReadLine();
                    if (line == null) break;

                    string trimmed = line.TrimStart();
                    if (trimmed.StartsWith("-- 源:", StringComparison.Ordinal))
                        return trimmed.Substring(5).Trim();
                }
            }
        }
        catch (IOException)
        {
            // 读不到旧文件不影响生成，静默忽略
        }
        catch (UnauthorizedAccessException)
        {
            // 同上
        }
        return null;
    }

    /// <summary>
    /// 获取 GoTable 所在预制体资产的路径，用于生成文件头注释。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <returns>预制体资产路径；场景对象返回场景路径或空字符串。</returns>
    private static string GetSourcePath(GoTable table)
    {
        GameObject go = table.gameObject;

        PrefabStage stage = PrefabStageUtility.GetPrefabStage(go);
        if (stage != null && !string.IsNullOrEmpty(stage.assetPath))
            return stage.assetPath;

        if (PrefabUtility.IsPartOfPrefabInstance(go))
            return PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(go);

        string assetPath = AssetDatabase.GetAssetPath(table);
        if (!string.IsNullOrEmpty(assetPath)) return assetPath;

        return go.scene.IsValid() ? go.scene.path : string.Empty;
    }

    /// <summary>
    /// 确保 Assets 下的目录存在（用 AssetDatabase 创建，避免 Unity 找不到新目录）。
    /// </summary>
    /// <param name="folder">相对项目根目录的目录路径。</param>
    private static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;

        string parent = Path.GetDirectoryName(folder);
        if (!string.IsNullOrEmpty(parent))
        {
            parent = parent.Replace('\\', '/');
            EnsureFolder(parent);
        }

        string leaf = Path.GetFileName(folder);
        if (!string.IsNullOrEmpty(leaf))
            AssetDatabase.CreateFolder(parent, leaf);
    }
}
