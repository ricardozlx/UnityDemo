using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// GoTable 的节点名 / 表名工具函数。
/// 运行时和编辑器共用；GoTable 本身只保留数据、扫描和绑定逻辑。
/// </summary>
public static class GoTableUtility
{
    /// <summary>
    /// 判断节点名是否以 @ 或 $ 开头。
    /// </summary>
    /// <param name="nodeName">节点名。</param>
    /// <returns>以 @ / $ 开头返回 true。</returns>
    public static bool IsPrefixedName(string nodeName)
    {
        return !string.IsNullOrEmpty(nodeName) && (nodeName[0] == '@' || nodeName[0] == '$');
    }

    /// <summary>
    /// 解析节点名：@_组件别名_字段名 / $_组件别名_字段名。
    /// </summary>
    /// <param name="nodeName">节点名。</param>
    /// <param name="prefix">解析出的前缀（@ 或 $）。</param>
    /// <param name="typeAlias">解析出的组件别名。</param>
    /// <param name="fieldName">解析出的字段名。</param>
    /// <returns>符合命名约定返回 true；否则返回 false。</returns>
    public static bool TryParseNodeName(string nodeName,
        out string prefix, out string typeAlias, out string fieldName)
    {
        prefix = null;
        typeAlias = null;
        fieldName = null;

        if (string.IsNullOrEmpty(nodeName) || nodeName.Length < 4) return false;
        if (nodeName[0] != '@' && nodeName[0] != '$') return false;
        if (nodeName[1] != '_') return false;

        int split = nodeName.IndexOf('_', 2);
        if (split <= 2 || split == nodeName.Length - 1) return false;

        prefix = nodeName.Substring(0, 1);
        typeAlias = nodeName.Substring(2, split - 2);
        fieldName = nodeName.Substring(split + 1);
        return true;
    }

    /// <summary>
    /// 相对根节点的路径（不含根节点名）。
    /// </summary>
    /// <param name="root">GoTable 根节点。</param>
    /// <param name="node">目标节点。</param>
    /// <returns>使用“/”连接的相对路径。</returns>
    public static string GetRelativePath(Transform root, Transform node)
    {
        if (node == null || node == root) return string.Empty;

        var parts = new List<string>();
        Transform current = node;
        while (current != null && current != root)
        {
            parts.Add(current.name);
            current = current.parent;
        }
        parts.Reverse();
        return string.Join("/", parts.ToArray());
    }

    /// <summary>
    /// 表名根：当前预制体根。
    /// Prefab Mode 和 Project 里的 prefab 资产都可以直接用 transform.root。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <returns>表名根节点；table 为 null 时返回 null。</returns>
    public static Transform GetNamingRoot(GoTable table)
    {
        return table != null ? table.transform.root : null;
    }

    /// <summary>
    /// 最终表名：覆盖值优先，否则按当前预制体根自动生成。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <returns>最终使用的表名。</returns>
    public static string GetTableName(GoTable table)
    {
        if (table == null) return string.Empty;
        return GetTableName(table, GetNamingRoot(table));
    }

    /// <summary>
    /// 自动表名：忽略覆盖值，按当前预制体根生成。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <returns>自动生成的表名。</returns>
    public static string GetDefaultTableName(GoTable table)
    {
        if (table == null) return string.Empty;
        return GetDefaultTableName(table.transform, GetNamingRoot(table));
    }

    /// <summary>
    /// 最终表名：覆盖值优先，否则按边界根自动生成。
    /// </summary>
    /// <param name="table">目标 GoTable。</param>
    /// <param name="stopAt">向上追溯的边界节点；为 null 时一直追溯到最外层。</param>
    /// <returns>最终使用的表名。</returns>
    public static string GetTableName(GoTable table, Transform stopAt)
    {
        if (table == null) return string.Empty;
        if (!string.IsNullOrEmpty(table.TableNameOverride))
            return table.TableNameOverride.Trim();

        return GetDefaultTableName(table.transform, stopAt);
    }

    /// <summary>
    /// 自动表名：从当前节点向上取到边界根，拼成帕斯卡命名后追加 GoTable。
    /// </summary>
    /// <param name="transform">表所在的节点。</param>
    /// <param name="stopAt">向上追溯的边界节点；为 null 时一直追溯到最外层。</param>
    /// <returns>自动生成的表名。</returns>
    public static string GetDefaultTableName(Transform transform, Transform stopAt)
    {
        if (transform == null) return string.Empty;

        var segments = new List<string>();
        for (Transform current = transform; current != null; current = current.parent)
        {
            bool isBoundary = current == stopAt;

            // 边界节点即使没挂 GoTable 也作为表名锚点（例如页面根 UIHome）
            if (current.GetComponent<GoTable>() != null || isBoundary)
                segments.Add(Pascalize(GetNameSegment(current.name)));

            if (isBoundary) break;
        }
        segments.Reverse();
        segments.RemoveAll(string.IsNullOrEmpty);

        string raw = string.Join("_", segments.ToArray());
        if (string.IsNullOrEmpty(raw)) raw = transform.name;

        return raw + "GoTable";
    }

    /// <summary>
    /// 取节点名用于表名的一段：@ / $ 节点取字段名，普通节点取节点名。
    /// </summary>
    /// <param name="nodeName">节点名。</param>
    /// <returns>表名片段。</returns>
    private static string GetNameSegment(string nodeName)
    {
        string prefix;
        string alias;
        string fieldName;
        if (TryParseNodeName(nodeName, out prefix, out alias, out fieldName))
            return fieldName;
        return nodeName;
    }

    /// <summary>
    /// 把节点名片段转换为帕斯卡命名，并去掉非法字符。
    /// </summary>
    /// <param name="raw">原始片段。</param>
    /// <returns>转换后的片段。</returns>
    private static string Pascalize(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;

        var sb = new StringBuilder(raw.Length);
        bool upperNext = true;
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            bool isAlpha = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
            bool isDigit = c >= '0' && c <= '9';
            if (!isAlpha && !isDigit)
            {
                upperNext = sb.Length > 0;
                continue;
            }

            if (upperNext && c >= 'a' && c <= 'z')
                c = (char)(c - 32);

            sb.Append(c);
            upperNext = false;
        }
        return sb.ToString();
    }
}
