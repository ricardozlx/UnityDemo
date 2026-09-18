using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class GoTableLuaGenerator
{

    [Tooltip("Lua 输出路径（相对于 Assets 文件夹）")]
    public static string luaOutputFolder = "Assets/LuaScripts/UI/GoTable";

    /// <summary>
    /// 根据 GoTable 生成 Lua 文件。
    /// </summary>
    public static void Generate(GoTable goTable)
    {
        if (!Directory.Exists(luaOutputFolder))
        {
            Directory.CreateDirectory(luaOutputFolder);
        }

        string tableName = goTable.GetTableName();
        string filePath = Path.Combine(luaOutputFolder, $"{tableName}.lua");
        string content = BuildLuaContent(goTable, tableName);

        File.WriteAllText(filePath, content, Encoding.UTF8);
        AssetDatabase.Refresh();
        Debug.Log($"GoTable: 生成 Lua 文件 -> {filePath}");
    }

    private static string BuildLuaContent(GoTable goTable, string tableName)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"---@class {tableName}");
        sb.AppendLine($"local {tableName} = {{}}");
        sb.AppendLine();

        foreach (var item in goTable.Items)
        {
            // 字段名与运行时 GetAutoTable 的 key 构造（typeAlias_fieldName）保持一致
            string typeName = item.component.GetType().FullName;
            sb.AppendLine($"---@type {typeName}");
            sb.AppendLine($"{tableName}.{item.typeAlias}_{item.fieldName} = nil");
            sb.AppendLine();
        }

        sb.AppendLine($"return {tableName}");
        return sb.ToString();
    }
}