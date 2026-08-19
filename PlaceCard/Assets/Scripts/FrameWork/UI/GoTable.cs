using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class GoTableItem
{
    public GameObject target;      // 目标节点
    public string typeAlias;       // 类型别名，如 "aortext"
    public string fieldName;       // 字段名，如 "pid"
    public Component component;    // 实际组件引用
    public string relativePath;    // 相对路径，便于运行时查找
}

[DisallowMultipleComponent]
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
    /// </summary>
    public void Refresh()
    {
        items.Clear();
        ScanNode(transform, true);

        // 检测重名字段
        HashSet<string> fieldNames = new HashSet<string>();
        for (int i = items.Count - 1; i >= 0; i--)
        {
            if (!fieldNames.Add(items[i].fieldName))
            {
                Debug.LogError($"GoTable 字段名重复: {items[i].fieldName}，节点: {items[i].target.name}", items[i].target);
                items.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 递归扫描节点。
    /// </summary>
    private void ScanNode(Transform node, bool isRoot)
    {
        // 解析节点名
        if (!TryParseNodeName(node.name, isRoot, out string prefix, out string typeAlias, out string fieldName))
        {
            // 非根节点且无有效前缀，继续扫描子节点
            if (!isRoot)
            {
                foreach (Transform child in node)
                    ScanNode(child, false);
            }
            return;
        }

        // 添加当前节点到列表
        if (prefix == "@" || prefix == "$")
        {
            AddItem(node, prefix, typeAlias, fieldName, isRoot);
        }

        // 如果当前节点是非根的 @ 作用域根，停止向下扫描
        if (!isRoot && prefix == "@")
            return;

        // 继续扫描子节点
        foreach (Transform child in node)
            ScanNode(child, false);
    }

    /// <summary>
    /// 添加一个导出项。
    /// </summary>
    private void AddItem(Transform node, string prefix, string typeAlias, string fieldName, bool isRoot)
    {
        GoTableItem item = new GoTableItem
        {
            target = node.gameObject,
            typeAlias = typeAlias,
            fieldName = fieldName,
            relativePath = GetRelativePath(node),
        };

        // 根节点必不为组件节点
        if (isRoot) return;


        // 尝试获取组件
        if (!string.IsNullOrEmpty(typeAlias))
        {
            if (UGUITypeMap.TryGetValue(typeAlias, out Type type))
            {
                Component comp = node.GetComponent(type);
                if (comp != null)
                {
                    item.component = comp;
                }
                else
                {
                    Debug.LogError($"GoTable: 节点 {node.name} 缺少组件 {type.Name}", node);
                    return;
                }
            }
            else
            {
                Debug.LogWarning($"GoTable: 未知的 UGUI 组件别名 '{typeAlias}'，节点: {node.name}", node);
                return;
            }
        }
        else
        {
            // 非根节点且没有类型别名，说明是纯作用域 @ 节点，但仍需记录（父表需要知道停止点）
            item.component = null;
        }

        items.Add(item);
    }

    /// <summary>
    /// 解析节点名。
    /// 根节点格式：@TableName（不带下划线）
    /// 普通节点格式：@_Type_field 或 $_Type_field
    /// </summary>
    public static bool TryParseNodeName(string nodeName, bool isRoot,
        out string prefix, out string typeAlias, out string fieldName)
    {
        prefix = null;
        typeAlias = null;
        fieldName = null;

        string[] str = nodeName.Split('_');

        if(!isRoot)
        {
            if(str.Length < 3) { return false; }

            prefix = str[0];
            typeAlias = str[1];
            fieldName = str[2];
        }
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
    /// 获取根节点的表名（去掉 @ 前缀，追加 GoTable）。
    /// </summary>
    public string GetTableName()
    {
        string nodeName = gameObject.name;
        if (nodeName.StartsWith("@"))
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
