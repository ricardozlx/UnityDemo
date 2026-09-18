using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua;

[Serializable]
[LuaCallCSharp]
public class GoTableItem
{
    public GameObject target;      // 目标节点
    public string typeAlias;       // 类型别名，如 "Text"
    public string fieldName;       // 字段名，如 "pid_2"（Lua 表字段为 typeAlias_fieldName）
    public Component component;    // 实际组件引用
    public string relativePath;    // 相对路径，便于运行时查找
}

[DisallowMultipleComponent]
[LuaCallCSharp]
public class GoTable : MonoBehaviour
{
    [SerializeField]
    private List<GoTableItem> items = new List<GoTableItem>();
    public IReadOnlyList<GoTableItem> Items => items;

    // 支持的 UGUI 组件别名映射（可扩展）
    private static readonly Dictionary<string, Type> UGUITypeMap = new Dictionary<string, Type>
    {
        { "Text", typeof(Text) },
        { "Image", typeof(Image) },
        { "RawImage", typeof(RawImage) },
        { "Button", typeof(Button) },
        { "Slider", typeof(Slider) },
        { "Toggle", typeof(Toggle) },
        { "InputField", typeof(InputField) },
        { "ScrollRect", typeof(ScrollRect) },
        { "Dropdown", typeof(Dropdown) },
        // 如需支持 TextMeshPro，可添加类似：
        // { "TMP_Text", typeof(TMPro.TMP_Text) },
    };

    /// <summary>
    /// 重新扫描并更新 items 列表。
    /// 注意：嵌套的 @ 节点拥有自己的 GoTable，需要对其单独调用 Refresh。
    /// </summary>
    public void Refresh()
    {
        items.Clear();
        ScanNode(transform, true);

        // 检测重复字段（保留先出现者；key 与 Lua 表字段名 typeAlias_fieldName 一致）
        HashSet<string> keys = new HashSet<string>();
        for (int i = 0; i < items.Count; i++)
        {
            string key = items[i].typeAlias + "_" + items[i].fieldName;
            if (!keys.Add(key))
            {
                Debug.LogError($"GoTable 字段名重复: {key}，节点: {items[i].target.name}", items[i].target);
                items.RemoveAt(i);
                i--;
            }
        }
    }

    /// <summary>
    /// 递归扫描节点。
    /// 根节点（如 xxxView，无前缀）不解析不导出。
    /// @ 节点：导出到本表后停止下钻，其子树归它自己的 GoTable。
    /// $ 节点：导出到本表后继续下钻。
    /// 无前缀但自带 GoTable 的节点：嵌套根边界，不导出、停止下钻。
    /// </summary>
    private void ScanNode(Transform node, bool isRoot)
    {
        // 根节点：仅递归扫描子节点
        if (isRoot)
        {
            foreach (Transform child in node)
                ScanNode(child, false);
            return;
        }

        if (TryParseNodeName(node.name, out string prefix, out string typeAlias, out string fieldName))
        {
            AddItem(node, typeAlias, fieldName);

            // @ 节点导出到父表，子节点归它自己的 GoTable
            if (prefix == "@")
            {
                if (node.GetComponent<GoTable>() == null)
                    Debug.LogError($"GoTable: @ 节点 {node.name} 未挂 GoTable 组件，其子节点不会被扫描进任何表", node);
                return;
            }
        }

        // 嵌套根边界：无前缀但自带 GoTable 的节点，其子树由它自己的表管理
        if (node.GetComponent<GoTable>() != null)
        {
            if (prefix == "$")
                Debug.LogWarning($"GoTable: $ 节点 {node.name} 同时挂有 GoTable 组件，其子节点仅由它自己的表管理", node);
            return;
        }

        // 继续扫描子节点
        foreach (Transform child in node)
            ScanNode(child, false);
    }

    /// <summary>
    /// 添加一个导出项。
    /// </summary>
    private void AddItem(Transform node, string typeAlias, string fieldName)
    {
        if (string.IsNullOrEmpty(typeAlias) || string.IsNullOrEmpty(fieldName))
        {
            Debug.LogError($"GoTable: 节点 {node.name} 名称格式错误，应为 @_类型别名_字段名 或 $_类型别名_字段名", node);
            return;
        }

        if (!UGUITypeMap.TryGetValue(typeAlias, out Type type))
        {
            Debug.LogWarning($"GoTable: 未知的 UGUI 组件别名 '{typeAlias}'，节点: {node.name}", node);
            return;
        }

        Component comp = node.GetComponent(type);
        if (comp == null)
        {
            Debug.LogError($"GoTable: 节点 {node.name} 缺少组件 {type.Name}", node);
            return;
        }

        items.Add(new GoTableItem
        {
            target = node.gameObject,
            typeAlias = typeAlias,
            fieldName = fieldName,
            component = comp,
            relativePath = GetRelativePath(node),
        });
    }

    /// <summary>
    /// 解析节点名。
    /// 返回 false 表示节点名不以 @ 或 $ 开头（普通节点）。
    /// 以 @/$ 开头但不符合 @_Type_field 格式时返回 true，typeAlias/fieldName 为 null，由 AddItem 报错。
    /// 字段名为第二个下划线之后的所有段：@_Text_pid_2 → fieldName "pid_2"。
    /// </summary>
    public static bool TryParseNodeName(string nodeName,
        out string prefix, out string typeAlias, out string fieldName)
    {
        prefix = null;
        typeAlias = null;
        fieldName = null;

        if (string.IsNullOrEmpty(nodeName))
            return false;

        char c = nodeName[0];
        if (c != '@' && c != '$')
            return false;

        prefix = c.ToString();
        string[] str = nodeName.Split('_');
        if (str.Length < 3)
            return true; // 有前缀但格式错误

        typeAlias = str[1];
        fieldName = string.Join("_", str, 2, str.Length - 2);
        return true;
    }

    /// <summary>
    /// 获取node相对于当前节点的相对路径
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    private string GetRelativePath(Transform node)
    {
        if (node == transform)
            return "";
        string path = node.name;
        Transform parent = node.parent;
        while (parent != null && parent != transform)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        return path;
    }

    /// <summary>
    /// 获取根节点的表名（去掉 @/$ 前缀，追加 GoTable）。
    /// </summary>
    public string GetTableName()
    {
        string nodeName = gameObject.name;
        if (nodeName.StartsWith("@") || nodeName.StartsWith("$"))
            nodeName = nodeName.Substring(1);
        return nodeName + "GoTable";
    }

    /// <summary>
    /// 清空扫描结果。
    /// </summary>
    public void Clear()
    {
        items.Clear();
    }
}
