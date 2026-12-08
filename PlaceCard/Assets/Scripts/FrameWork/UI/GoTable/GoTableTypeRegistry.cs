using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GoTable 节点名里的「组件别名」注册表。
///
/// 约定：节点名 = 前缀 + "_" + 组件别名 + "_" + 字段名，例如
///   $_image_icon        图片
///   @_trans_activity    子表边界（节点上挂 GoTable）
///
/// 别名与组件全称以 Docs/GoTable组件别名表.md 为准。
/// </summary>
public static class GoTableTypeRegistry
{
    private static readonly Dictionary<string, Type[]> Aliases =
        new Dictionary<string, Type[]>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 注册内置别名（文本、UGUI、布局、节点等）。
    /// </summary>
    static GoTableTypeRegistry()
    {
        // ---------- 文本 ----------
        // 文本统一用 TMP；老预设里如果还是 UGUI Text，则自动回退
        Register("text", typeof(TMP_Text), typeof(UnityEngine.UI.Text));
        Register("tmp", typeof(TMP_Text));
        Register("tmptext", typeof(TMP_Text));
        Register("textmeshpro", typeof(TextMeshProUGUI));
        Register("textmeshprogui", typeof(TextMeshProUGUI));
        Register("textmeshpro3d", typeof(TextMeshPro));

        // ---------- 常用 UGUI ----------
        Register("image", typeof(Image));
        Register("rawimage", typeof(RawImage));
        Register("button", typeof(Button));
        Register("toggle", typeof(Toggle));
        Register("togglegroup", typeof(ToggleGroup));
        Register("slider", typeof(Slider));
        Register("scrollbar", typeof(Scrollbar));
        Register("scrollrect", typeof(ScrollRect));
        Register("scroll", typeof(ScrollRect));
        Register("input", typeof(TMP_InputField), typeof(InputField));
        Register("inputfield", typeof(TMP_InputField), typeof(InputField));
        Register("tmpinput", typeof(TMP_InputField));
        Register("tmpinputfield", typeof(TMP_InputField));
        Register("dropdown", typeof(TMP_Dropdown), typeof(Dropdown));
        Register("tmpdropdown", typeof(TMP_Dropdown));
        Register("graphic", typeof(Graphic));
        Register("maskablegraphic", typeof(MaskableGraphic));
        Register("mask", typeof(Mask));
        Register("rectmask2d", typeof(RectMask2D));
        Register("canvas", typeof(Canvas));
        Register("canvasgroup", typeof(CanvasGroup));
        Register("canvasrenderer", typeof(CanvasRenderer));
        Register("eventtrigger", typeof(UnityEngine.EventSystems.EventTrigger));

        // ---------- 布局 ----------
        Register("layoutgroup", typeof(LayoutGroup));
        Register("horizontallayoutgroup", typeof(HorizontalLayoutGroup));
        Register("verticallayoutgroup", typeof(VerticalLayoutGroup));
        Register("gridlayoutgroup", typeof(GridLayoutGroup));
        Register("contentsizefitter", typeof(ContentSizeFitter));
        Register("layoutelement", typeof(LayoutElement));

        // ---------- 节点 / 其它 ----------
        Register("rect", typeof(RectTransform));
        Register("recttransform", typeof(RectTransform));
        Register("trans", typeof(Transform));
        Register("transform", typeof(Transform));
        Register("animator", typeof(Animator));
        Register("camera", typeof(Camera));
        Register("particlesystem", typeof(ParticleSystem));
    }

    /// <summary>
    /// 注册一个组件别名及其候选组件类型。
    /// </summary>
    /// <param name="alias">别名，大小写不敏感。</param>
    /// <param name="types">候选组件类型，按优先级排列。</param>
    private static void Register(string alias, params Type[] types)
    {
        Aliases[alias] = types;
    }

    /// <summary>
    /// 在节点上解析别名对应的组件。
    /// </summary>
    /// <param name="node">目标节点。</param>
    /// <param name="alias">组件别名。</param>
    /// <param name="component">解析到的组件。</param>
    /// <param name="luaType">组件实际类型的 EmmyLua 名称。</param>
    /// <returns>找到组件返回 true。</returns>
    public static bool TryResolve(Transform node, string alias,
        out Component component, out string luaType)
    {
        component = null;
        luaType = null;

        if (node == null || string.IsNullOrEmpty(alias)) return false;

        if (!Aliases.TryGetValue(alias, out Type[] types))
        {
            Debug.LogError("GoTable: 未注册的组件别名 '" + alias + "'", node);
            return false;
        }

        for (int i = 0; i < types.Length; i++)
        {
            Component found = node.GetComponent(types[i]);
            if (found == null) continue;

            component = found;
            luaType = GetLuaTypeName(found.GetType());
            return true;
        }

        Debug.LogError("GoTable: 节点缺少组件 '" + alias + "'", node);
        return false;
    }

    /// <summary>
    /// 组件类型在 EmmyLua 里的名称。
    /// 例如 UnityEngine.UI.Text / TMPro.TextMeshProUGUI / 自定义类型的完整命名空间。
    /// </summary>
    /// <param name="type">组件类型。</param>
    /// <returns>EmmyLua 使用的类型名；type 为 null 时返回 "any"。</returns>
    public static string GetLuaTypeName(Type type)
    {
        if (type == null) return "any";

        string name = type.FullName;
        if (string.IsNullOrEmpty(name)) name = type.Name;

        name = name.Replace('+', '.');
        int generic = name.IndexOf('`');
        if (generic >= 0) name = name.Substring(0, generic);
        return name;
    }
}
