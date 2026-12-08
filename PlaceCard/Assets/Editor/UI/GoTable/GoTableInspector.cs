using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// GoTable 自定义 Inspector：
///   - 显示表名、生成路径、包含的节点；
///   - 提供「刷新节点列表」（改完预制体后点一下）和「生成 Lua」按钮；
///   - 节点被改名/删除、组件丢失时给出提示。
/// </summary>
[CustomEditor(typeof(GoTable))]
public class GoTableInspector : Editor
{
    private SerializedProperty tableNameOverride;
    private SerializedProperty disableAutoRefreshOnSave;
    private SerializedProperty disableAutoGenerateLuaOnSave;
    private bool showRules;
    private bool showNodes = true;
    private Vector2 nodesScroll;

    private GUIStyle keyStyle;
    private GUIStyle typeStyle;
    private GUIStyle pathStyle;
    private GUIStyle warnStyle;
    private GUIStyle boundaryStyle;
    private GUIStyle componentStyle;

    /// <summary>
    /// 初始化 Inspector 用到的 SerializedProperty 和样式。
    /// </summary>
    private void OnEnable()
    {
        tableNameOverride = serializedObject.FindProperty("tableNameOverride");
        disableAutoRefreshOnSave = serializedObject.FindProperty("disableAutoRefreshOnSave");
        disableAutoGenerateLuaOnSave = serializedObject.FindProperty("disableAutoGenerateLuaOnSave");

        keyStyle = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Bold };
        typeStyle = new GUIStyle(EditorStyles.miniLabel);
        pathStyle = new GUIStyle(EditorStyles.miniLabel);
        pathStyle.normal.textColor = new Color(0.62f, 0.62f, 0.62f);
        warnStyle = new GUIStyle(EditorStyles.miniLabel);
        warnStyle.normal.textColor = new Color(0.95f, 0.55f, 0.35f);
        boundaryStyle = new GUIStyle(EditorStyles.miniLabel) { fontStyle = FontStyle.Bold };
        boundaryStyle.normal.textColor = new Color(1f, 0.72f, 0.25f);
        componentStyle = new GUIStyle(EditorStyles.miniLabel) { fontStyle = FontStyle.Bold };
        componentStyle.normal.textColor = new Color(0.45f, 0.78f, 1f);
    }

    /// <summary>
    /// 绘制 GoTable 的完整 Inspector。
    /// </summary>
    public override void OnInspectorGUI()
    {
        GoTable table = target as GoTable;
        serializedObject.Update();

        DrawHeader(table);
        DrawTableName(table);
        DrawActions(table);
        DrawIssues(table);
        DrawNodes(table);

        serializedObject.ApplyModifiedProperties();
    }

    /// <summary>
    /// 绘制标题和命名规则说明。
    /// </summary>
    /// <param name="table">当前编辑的 GoTable。</param>
    private void DrawHeader(GoTable table)
    {
        EditorGUILayout.Space(2);
        EditorGUILayout.LabelField("GoTable 节点绑定表", EditorStyles.boldLabel);

        showRules = EditorGUILayout.Foldout(showRules,
            "命名规则", true);
        if (showRules)
        {
            EditorGUILayout.HelpBox(
                "节点名格式：前缀_组件别名_字段名\n" +
                "  $_text_title      导出文本组件，并继续向下扫描\n" +
                "  $_image_icon      导出图片组件，并继续向下扫描\n" +
                "  @_rect_content    导出该节点并停止下钻；该节点子树归它自己的表\n\n" +
                "别名不区分大小写(但最好使用小写)，生成到 Lua 的字段名统一为「别名_字段名」(小写)。\n" +
                "文本统一使用 TextMeshPro；组件别名见 Docs/GoTable组件别名表.md。\n" +
                "根节点如果自己带 @ / $ 前缀，也会被导出；无前缀的根节点只扫描子节点。",
                MessageType.None);
        }
        EditorGUILayout.Space(2);
    }

    /// <summary>
    /// 绘制表名、覆盖值和 Lua 输出路径。
    /// </summary>
    /// <param name="table">当前编辑的 GoTable。</param>
    private void DrawTableName(GoTable table)
    {
        string defaultName = GoTableUtility.GetDefaultTableName(table);
        string effectiveName = GoTableUtility.GetTableName(table);

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField("表名", GUILayout.Width(EditorGUIUtility.labelWidth - 4));
            EditorGUILayout.LabelField(effectiveName, EditorStyles.boldLabel);

            if (!string.IsNullOrEmpty(table.TableNameOverride) &&
                GUILayout.Button("恢复自动", EditorStyles.miniButton, GUILayout.Width(66)))
            {
                serializedObject.Update();
                tableNameOverride.stringValue = string.Empty;
                serializedObject.ApplyModifiedProperties();
                GUI.FocusControl(null);
                effectiveName = defaultName;
            }
        }

        EditorGUILayout.PropertyField(tableNameOverride,
            new GUIContent("表名覆盖", "留空时自动生成：" + defaultName));

        if (string.IsNullOrEmpty(table.TableNameOverride))
        {
            EditorGUILayout.LabelField("自动表名", defaultName, pathStyle);
        }

        string outputPath = GoTableLuaGenerator.GetOutputPath(effectiveName);
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label("Lua 文件", pathStyle, GUILayout.Width(52));
            EditorGUILayout.SelectableLabel(outputPath, pathStyle,
                GUILayout.Height(EditorGUIUtility.singleLineHeight));

            bool exists = File.Exists(Path.GetFullPath(outputPath));
            if (exists && GUILayout.Button("定位", EditorStyles.miniButton, GUILayout.Width(40)))
            {
                Object asset = AssetDatabase.LoadMainAssetAtPath(outputPath);
                if (asset != null) EditorGUIUtility.PingObject(asset);
            }
            if (!exists)
                GUILayout.Label("未生成", warnStyle, GUILayout.Width(48));
        }

        EditorGUILayout.Space(4);
    }

    /// <summary>
    /// 绘制保存自动刷新开关、刷新/生成按钮和嵌套表提示。
    /// 场景对象、场景实例和嵌套预制体的刷新/生成按钮会置灰。
    /// </summary>
    /// <param name="table">当前编辑的 GoTable。</param>
    private void DrawActions(GoTable table)
    {
        bool isPrefabAsset = GoTableEditor.IsPrefabAssetTable(table);
        bool isNestedPrefab = GoTableEditor.IsNestedPrefabTable(table);
        bool canOperate = isPrefabAsset && !isNestedPrefab;

        if (!isPrefabAsset)
        {
            EditorGUILayout.HelpBox(
                "GoTable 只用于预制体资产（Prefab Mode 或 Project 里的 prefab）；场景对象/场景实例的刷新和生成已置灰。",
                MessageType.Warning);
        }
        else if (isNestedPrefab)
        {
            EditorGUILayout.HelpBox(
                "这是嵌套预制体里的 GoTable；刷新和生成已置灰，请打开对应的嵌套预制体资产。",
                MessageType.Warning);
        }

        bool autoRefresh = table.AutoRefreshOnSave;
        bool newAutoRefresh = EditorGUILayout.Toggle(
            new GUIContent("保存前自动刷新",
                "Prefab Mode 的自动保存 / Ctrl+S 在写盘前刷新当前 prefab 内所有开启此选项的 GoTable"),
            autoRefresh);

        if (newAutoRefresh != autoRefresh)
        {
            disableAutoRefreshOnSave.boolValue = !newAutoRefresh;
            autoRefresh = newAutoRefresh;
        }

        bool autoLua = table.AutoGenerateLuaOnSave;
        using (new EditorGUI.DisabledScope(!autoRefresh))
        {
            bool newAutoLua = EditorGUILayout.Toggle(
                new GUIContent("同时更新 Lua 文件",
                    "保存前刷新后，自动重写该 GoTable 的 .lua 文件；内容不变时不写"),
                autoLua);

            if (newAutoLua != autoLua)
            {
                disableAutoGenerateLuaOnSave.boolValue = !newAutoLua;
                autoLua = newAutoLua;
            }
        }

        EditorGUILayout.LabelField(
            !autoRefresh
                ? "已关闭：保存前不会自动扫描"
                : autoLua
                    ? "仅 Prefab Mode；先刷新 GoTable，保存后更新 Lua（根节点 UIHome 也会刷新）"
                    : "仅 Prefab Mode；只刷新 GoTable，不写 Lua",
            pathStyle);

        EditorGUILayout.Space(4);

        using (new EditorGUI.DisabledScope(!canOperate))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("刷新节点列表", GUILayout.Height(28)))
                {
                    serializedObject.ApplyModifiedProperties();
                    GoTableEditor.RefreshTable(table);
                    serializedObject.Update();
                    GUI.FocusControl(null);
                    Repaint();
                }

                if (GUILayout.Button("生成 Lua", GUILayout.Height(28)))
                {
                    serializedObject.ApplyModifiedProperties();
                    GoTableEditor.GenerateTablesWithLog(new List<GoTable> { table }, true);
                    serializedObject.Update();
                    GUI.FocusControl(null);
                    Repaint();
                }
            }

            GoTable[] all = table.GetComponentsInChildren<GoTable>(true);
            if (all.Length > 1)
            {
                EditorGUILayout.HelpBox(
                    "当前层级内还有 " + (all.Length - 1) + " 个嵌套 GoTable（@ 子表 / 嵌套根），" +
                    "它们需要各自刷新和生成。", MessageType.None);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("刷新层级内全部", EditorStyles.miniButton))
                    {
                        serializedObject.ApplyModifiedProperties();
                        GoTableEditor.RefreshTables(all);
                        serializedObject.Update();
                        GUI.FocusControl(null);
                        Repaint();
                    }

                    if (GUILayout.Button("生成层级内全部", EditorStyles.miniButton))
                    {
                        serializedObject.ApplyModifiedProperties();
                        GoTableEditor.GenerateTablesWithLog(all, true);
                        serializedObject.Update();
                        GUI.FocusControl(null);
                        Repaint();
                    }
                }
            }
        }

        EditorGUILayout.Space(4);
    }

    /// <summary>
    /// 绘制上次刷新留下的错误和警告。
    /// </summary>
    /// <param name="table">当前编辑的 GoTable。</param>
    private void DrawIssues(GoTable table)
    {
        IReadOnlyList<string> errors = table.LastErrors;
        IReadOnlyList<string> warnings = table.LastWarnings;

        if (errors != null && errors.Count > 0)
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("上次刷新发现 " + errors.Count + " 个错误：");
            for (int i = 0; i < errors.Count && i < 8; i++)
                builder.AppendLine("• " + errors[i]);
            if (errors.Count > 8) builder.AppendLine("…");
            EditorGUILayout.HelpBox(builder.ToString().TrimEnd(), MessageType.Error);
        }

        if (warnings != null && warnings.Count > 0)
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("上次刷新发现 " + warnings.Count + " 个警告：");
            for (int i = 0; i < warnings.Count && i < 8; i++)
                builder.AppendLine("• " + warnings[i]);
            if (warnings.Count > 8) builder.AppendLine("…");
            EditorGUILayout.HelpBox(builder.ToString().TrimEnd(), MessageType.Warning);
        }

        if (errors != null && errors.Count > 0)
            EditorGUILayout.Space(2);
    }

    /// <summary>
    /// 绘制包含节点列表、表头和统计信息。
    /// </summary>
    /// <param name="table">当前编辑的 GoTable。</param>
    private void DrawNodes(GoTable table)
    {
        IReadOnlyList<GoTableItem> items = table.Items;
        int count = items != null ? items.Count : 0;

        showNodes = EditorGUILayout.Foldout(showNodes, "包含节点 (" + count + ")", true);
        if (!showNodes) return;

        if (count == 0)
        {
            EditorGUILayout.HelpBox(
                "还没有扫描到节点。\n" +
                "确认子节点按「$_组件别名_字段名 / @_组件别名_字段名」命名后，点「刷新节点列表」。",
                MessageType.Info);
            return;
        }

        using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
        {
            GUILayout.Label("前缀", EditorStyles.miniBoldLabel, GUILayout.Width(24));
            GUILayout.Label("Lua 字段 / 节点路径", EditorStyles.miniBoldLabel);
            GUILayout.Label("组件类型", EditorStyles.miniBoldLabel, GUILayout.Width(118));
            GUILayout.Space(84);
        }

        float height = Mathf.Clamp(count * 36f + 4f, 24f, 280f);
        nodesScroll = EditorGUILayout.BeginScrollView(nodesScroll,
            false, false, GUILayout.Height(height));

        for (int i = 0; i < count; i++)
        {
            GoTableItem item = items[i];
            if (item == null) continue;

            DrawNodeRow(item);
        }

        EditorGUILayout.EndScrollView();

        int boundaryCount = 0;
        for (int i = 0; i < count; i++)
        {
            GoTableItem item = items[i];
            if (item != null && item.prefix == GoTable.PrefixSubTable &&
                !string.IsNullOrEmpty(item.relativePath))
            {
                boundaryCount++;
            }
        }
        EditorGUILayout.LabelField(
            "共 " + count + " 个节点，其中 @ 子表边界 " + boundaryCount + " 个。",
            pathStyle);

        EditorGUILayout.Space(2);
    }

    /// <summary>
    /// 绘制单个绑定项的一行（字段、组件类型、路径、状态和定位按钮）。
    /// </summary>
    /// <param name="item">要绘制的绑定项。</param>
    private void DrawNodeRow(GoTableItem item)
    {
        bool missing = item.target == null || item.component == null;
        bool renamed = false;

        if (item.target != null)
        {
            string prefix;
            string alias;
            string field;
            bool parsed = GoTableUtility.TryParseNodeName(item.target.name, out prefix, out alias, out field);
            renamed = !parsed ||
                      prefix != item.prefix ||
                      !string.Equals(alias, item.typeAlias, System.StringComparison.OrdinalIgnoreCase) ||
                      field != item.fieldName;
        }

        string typeName = item.componentType ?? string.Empty;
        int dot = typeName.LastIndexOf('.');
        string shortType = dot >= 0 ? typeName.Substring(dot + 1) : typeName;
        string path = string.IsNullOrEmpty(item.relativePath) ? "<自身>" : item.relativePath;

        using (new EditorGUILayout.HorizontalScope())
        {
            GUIStyle prefixStyle = item.prefix == GoTable.PrefixSubTable ? boundaryStyle : componentStyle;
            string prefixText = string.IsNullOrEmpty(item.prefix) ? "?" : item.prefix;
            GUILayout.Label(new GUIContent(prefixText, "节点前缀：@ 子表边界 / $ 组件引用"),
                prefixStyle, GUILayout.Width(24));

            GUILayout.Label(new GUIContent(item.Key, "Lua 字段名"), keyStyle,
                GUILayout.MinWidth(90));

            GUILayout.Label(new GUIContent(shortType, typeName), typeStyle, GUILayout.Width(118));

            if (missing)
            {
                GUILayout.Label(new GUIContent("失效", "节点或组件已丢失，请刷新"), warnStyle,
                    GUILayout.Width(44));
            }
            else if (renamed)
            {
                GUILayout.Label(new GUIContent("待刷新", "节点名已变化，请刷新"), warnStyle,
                    GUILayout.Width(44));
            }
            else
            {
                GUILayout.Space(44);
            }

            if (item.target != null &&
                GUILayout.Button(new GUIContent("定位", "在 Hierarchy 中高亮该节点"),
                    EditorStyles.miniButton, GUILayout.Width(38)))
            {
                EditorGUIUtility.PingObject(item.target);
            }
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Space(24);
            GUILayout.Label(new GUIContent(path, path), pathStyle);
        }
    }
}
