using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;

/// <summary>
/// GoTable 中的一条节点绑定。
/// Lua 侧通过 GetGoTable 读取，字段名为 Key（别名_字段名）。
/// </summary>
[Serializable]
[LuaCallCSharp]
public class GoTableItem
{
    [Tooltip("目标节点")]
    public GameObject target;

    [Tooltip("节点前缀：@ = 子表边界，$ = 普通组件引用")]
    public string prefix;

    [Tooltip("组件别名（小写规范化）")]
    public string typeAlias;

    [Tooltip("字段名（保留原始大小写）")]
    public string fieldName;

    [Tooltip("组件类型全名，用于生成 EmmyLua 注解")]
    public string componentType;

    [Tooltip("组件引用")]
    public Component component;

    [Tooltip("相对 GoTable 根节点的路径")]
    public string relativePath;

    /// <summary>Lua 表中的字段名：组件别名_字段名。</summary>
    public string Key
    {
        get { return typeAlias + "_" + fieldName; }
    }

    /// <summary>
    /// 返回该绑定项的调试字符串。
    /// </summary>
    /// <returns>字段名、组件类型和相对路径组成的字符串。</returns>
    public override string ToString()
    {
        return Key + " -> " + componentType + " (" + relativePath + ")";
    }
}

/// <summary>
/// 一次扫描的结果。Scan() / Scan(false) 只返回结果，不修改场景（检查用）；
/// Scan(true) 会给未挂 GoTable 的 @ 节点自动补组件（刷新/保存用）。
/// </summary>
public sealed class GoTableScanResult
{
    public readonly List<GoTableItem> Items = new List<GoTableItem>();
    public readonly List<string> Errors = new List<string>();
    public readonly List<string> Warnings = new List<string>();

    /// <summary>其中 @ 子表边界的数量。</summary>
    public int BoundaryCount;
}

/// <summary>
/// 节点绑定表：把按命名约定标记的 UGUI 节点收集成一张表，
/// 编辑器里刷新/生成 Lua，运行时由 Lua 的 GetGoTable 读取。
///
/// 扫描范围（以挂 GoTable 的节点为根）：
///   1. 根节点自身（如果根节点名带 @ / $ 前缀，同样会导出）；
///   2. 根节点子树中所有 $ 节点；
///   3. 每条分支上遇到的第一个 @ 节点（它自己挂 GoTable，子树归它自己的表）。
/// @ 节点导出到父表后停止下钻；$ 节点导出后继续下钻；
/// 无前缀但挂了 GoTable 的节点是嵌套表边界，父表不导出也不下钻。
/// </summary>
[DisallowMultipleComponent]
[LuaCallCSharp]
[AddComponentMenu("UI/GoTable")]
public class GoTable : MonoBehaviour
{
    public const string PrefixSubTable = "@";
    public const string PrefixComponent = "$";

    [SerializeField]
    [Tooltip("自定义表名（Lua 类名/文件名）；留空时自动生成")]
    private string tableNameOverride = string.Empty;

    [SerializeField]
    [Tooltip("关闭后，Prefab 保存前不再自动刷新（默认开启）")]
    private bool disableAutoRefreshOnSave;

    [SerializeField]
    [Tooltip("关闭后，Prefab 保存前刷新后不自动重写 Lua 文件（默认开启）")]
    private bool disableAutoGenerateLuaOnSave;

    [SerializeField]
    private List<GoTableItem> items = new List<GoTableItem>();

    [NonSerialized] private List<string> lastErrors = new List<string>();
    [NonSerialized] private List<string> lastWarnings = new List<string>();

    /// <summary>扫描结果（只读）。</summary>
    public IReadOnlyList<GoTableItem> Items
    {
        get { return items; }
    }

    /// <summary>最近一次 Refresh 的错误（不序列化）。</summary>
    public IReadOnlyList<string> LastErrors
    {
        get { return lastErrors; }
    }

    /// <summary>最近一次 Refresh 的警告（不序列化）。</summary>
    public IReadOnlyList<string> LastWarnings
    {
        get { return lastWarnings; }
    }

    /// <summary>当前绑定项数量。</summary>
    public int ItemCount
    {
        get { return items != null ? items.Count : 0; }
    }

    /// <summary>Inspector 里填写的表名覆盖值；为空时自动生成。</summary>
    public string TableNameOverride
    {
        get { return tableNameOverride; }
        set { tableNameOverride = value ?? string.Empty; }
    }

    /// <summary>
    /// Prefab 保存前是否自动刷新（默认开启）。
    /// 序列化用反向字段，保证旧预制体反序列化时默认就是开启。
    /// </summary>
    public bool AutoRefreshOnSave
    {
        get { return !disableAutoRefreshOnSave; }
        set { disableAutoRefreshOnSave = !value; }
    }

    /// <summary>
    /// Prefab 保存前刷新后，是否自动重写对应的 Lua 文件（默认开启）。
    /// 序列化同样用反向字段，保证旧预制体默认开启。
    /// </summary>
    public bool AutoGenerateLuaOnSave
    {
        get { return !disableAutoGenerateLuaOnSave; }
        set { disableAutoGenerateLuaOnSave = !value; }
    }

    /// <summary>
    /// 按索引取项，供 Lua 侧用 0-based 下标遍历。
    /// </summary>
    /// <param name="index">从 0 开始的索引。</param>
    /// <returns>对应项；越界或列表为空时返回 null。</returns>
    public GoTableItem GetItemAt(int index)
    {
        if (items == null || index < 0 || index >= items.Count) return null;
        return items[index];
    }

    /// <summary>
    /// 按字段名（别名_字段名）查找绑定项。
    /// </summary>
    /// <param name="key">字段名，格式为“别名_字段名”。</param>
    /// <param name="item">找到的绑定项；未找到时为 null。</param>
    /// <returns>找到返回 true，否则返回 false。</returns>
    public bool TryGetItem(string key, out GoTableItem item)
    {
        if (items != null && !string.IsNullOrEmpty(key))
        {
            for (int i = 0; i < items.Count; i++)
            {
                GoTableItem current = items[i];
                if (current != null && current.Key == key)
                {
                    item = current;
                    return true;
                }
            }
        }
        item = null;
        return false;
    }

    /// <summary>
    /// 按字段名取组件，C# 侧调试/兜底用。
    /// </summary>
    /// <param name="key">字段名，格式为“别名_字段名”。</param>
    /// <returns>对应组件；未找到时返回 null。</returns>
    public Component GetComponentByKey(string key)
    {
        GoTableItem item;
        return TryGetItem(key, out item) ? item.component : null;
    }

    /// <summary>
    /// 运行时兜底：编辑器忘记刷新、items 为空时重新扫描一次。
    /// </summary>
    private void Awake()
    {
        // 编辑器里忘记点「刷新」时，运行时兜底重建，避免整张表为空。
        if (items == null || items.Count == 0)
            Refresh();
    }

    /// <summary>
    /// 重新扫描并覆盖 items（输出警告）。
    /// </summary>
    public void Refresh()
    {
        Refresh(true, null);
    }

    /// <summary>
    /// 重新扫描并覆盖 items。
    /// </summary>
    /// <param name="logWarnings">是否输出警告日志；false 时仍输出错误。</param>
    public void Refresh(bool logWarnings)
    {
        Refresh(logWarnings, null);
    }

    /// <summary>
    /// 重新扫描并覆盖 items。
    /// </summary>
    /// <param name="logWarnings">是否输出警告日志；false 时仍输出错误。</param>
    /// <param name="isNestedPrefabRoot">编辑器传入的嵌套预制体实例根判定；返回 true 的节点只作为边界，不修改。</param>
    public void Refresh(bool logWarnings, Func<Transform, bool> isNestedPrefabRoot)
    {
        GoTableScanResult result = Scan(true, isNestedPrefabRoot);

        items = result.Items;
        lastErrors = result.Errors;
        lastWarnings = result.Warnings;

        for (int i = 0; i < lastErrors.Count; i++)
            Debug.LogError("[GoTable:" + name + "] " + lastErrors[i], this);
        if (logWarnings)
        {
            for (int i = 0; i < lastWarnings.Count; i++)
                Debug.LogWarning("[GoTable:" + name + "] " + lastWarnings[i], this);
        }
    }

    /// <summary>
    /// 只扫描，不修改场景（编辑器「检查」用）。
    /// </summary>
    /// <returns>扫描结果。</returns>
    public GoTableScanResult Scan()
    {
        return Scan(false, null);
    }

    /// <summary>
    /// 扫描当前层级。
    /// </summary>
    /// <param name="autoAddGoTables">true 时给未挂 GoTable 的 @ 节点自动补组件；false 只记录 warning。</param>
    /// <returns>扫描结果。</returns>
    public GoTableScanResult Scan(bool autoAddGoTables)
    {
        return Scan(autoAddGoTables, null);
    }

    /// <summary>
    /// 扫描当前层级。
    /// </summary>
    /// <param name="autoAddGoTables">true 时给未挂 GoTable 的 @ 节点自动补组件；false 只记录 warning。</param>
    /// <param name="isNestedPrefabRoot">编辑器传入的嵌套预制体实例根判定；返回 true 的节点只作为边界，不修改。</param>
    /// <returns>扫描结果。</returns>
    public GoTableScanResult Scan(bool autoAddGoTables, Func<Transform, bool> isNestedPrefabRoot)
    {
        GoTableScanResult result = new GoTableScanResult();
        HashSet<string> keys = new HashSet<string>(StringComparer.Ordinal);
        ScanNode(transform, true, result, keys, autoAddGoTables, isNestedPrefabRoot);

        // 统计真正下钻遇到的 @ 边界（根节点自身即使带 @ 也不算子表边界）
        for (int i = 0; i < result.Items.Count; i++)
        {
            GoTableItem item = result.Items[i];
            if (item.prefix == PrefixSubTable && !string.IsNullOrEmpty(item.relativePath))
                result.BoundaryCount++;
        }

        return result;
    }

    /// <summary>
    /// 递归扫描一个节点，把符合条件的节点写入扫描结果。
    /// </summary>
    /// <param name="node">当前节点。</param>
    /// <param name="isRoot">是否为本次扫描的根节点。</param>
    /// <param name="result">扫描结果。</param>
    /// <param name="keys">已使用的字段名，用于去重。</param>
    /// <param name="autoAddGoTables">是否自动给 @ 节点补 GoTable。</param>
    /// <param name="isNestedPrefabRoot">嵌套预制体实例根判定；返回 true 的节点只作为边界。</param>
    private void ScanNode(Transform node, bool isRoot, GoTableScanResult result, HashSet<string> keys,
        bool autoAddGoTables, Func<Transform, bool> isNestedPrefabRoot)
    {
        if (node == null) return;

        // 嵌套预制体实例根：约定不做任何修改，只作为边界。
        bool stopAtNestedPrefab = !isRoot && isNestedPrefabRoot != null && isNestedPrefabRoot(node);

        if (GoTableUtility.IsPrefixedName(node.name))
        {
            string prefix;
            string typeAlias;
            string fieldName;
            if (!GoTableUtility.TryParseNodeName(node.name, out prefix, out typeAlias, out fieldName))
                return;

            AddItem(node, prefix, typeAlias, fieldName, result, keys);

            // 嵌套预制体根即使名字带 @/$，也只读取后停止：不补 GoTable、不下钻。
            if (stopAtNestedPrefab) return;

            // @ 是子表边界：它自己的 GoTable 负责其子树
            if (!isRoot && prefix == PrefixSubTable)
            {
                GoTable childTable = node.GetComponent<GoTable>();
                if (childTable == null && autoAddGoTables)
                {
                    childTable = node.gameObject.AddComponent<GoTable>();
                    if (childTable.ItemCount == 0)
                        childTable.Refresh(false, isNestedPrefabRoot);
                }
                return;
            }
        }

        if (stopAtNestedPrefab) return;

        // 无前缀但挂 GoTable 的节点是表边界：父表不导出、不下钻。
        if (!isRoot && node.GetComponent<GoTable>() != null)
            return;

        for (int i = 0; i < node.childCount; i++)
            ScanNode(node.GetChild(i), false, result, keys, autoAddGoTables, isNestedPrefabRoot);
    }

    /// <summary>
    /// 校验并添加一个绑定项。
    /// </summary>
    /// <param name="node">目标节点。</param>
    /// <param name="prefix">节点前缀（@ 或 $）。</param>
    /// <param name="rawAlias">节点名里的组件别名（原始大小写）。</param>
    /// <param name="fieldName">字段名。</param>
    /// <param name="result">扫描结果。</param>
    /// <param name="keys">已使用的字段名，用于去重。</param>
    private void AddItem(Transform node, string prefix, string rawAlias, string fieldName,
        GoTableScanResult result, HashSet<string> keys)
    {
        string alias = rawAlias.ToLowerInvariant();
        string key = alias + "_" + fieldName;
        if (!keys.Add(key))
        {
            Debug.LogError("GoTable: 字段名重复 '" + key + "'", node);
            return;
        }

        Component component;
        string luaType;
        if (!GoTableTypeRegistry.TryResolve(node, alias, out component, out luaType))
            return;

        result.Items.Add(new GoTableItem
        {
            target = node.gameObject,
            prefix = prefix,
            typeAlias = alias,
            fieldName = fieldName,
            componentType = luaType,
            component = component,
            relativePath = GoTableUtility.GetRelativePath(transform, node),
        });
    }
}
