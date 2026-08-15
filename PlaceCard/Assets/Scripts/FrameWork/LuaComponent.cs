using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XLua;

[CSharpCallLua]
public class LuaComponent : MonoBehaviour
{
    // Lua表
    public LuaTable table;

    UnityAction<LuaTable> luaAwake;
    UnityAction<LuaTable> luaOnEnable;
    UnityAction<LuaTable> luaStart;
    UnityAction<LuaTable> luaFixedUpdate;
    UnityAction<LuaTable> luaUpdate;
    UnityAction<LuaTable> luaLateUpdate;
    UnityAction<LuaTable> luaOnDisable;
    UnityAction<LuaTable> luaDestroy;

    /// <summary>
    /// 添加一个lua组件
    /// </summary>
    /// <param name="go"></param>
    /// <param name="tableClass"></param>
    /// <returns></returns>
    public static LuaTable Add(GameObject go, LuaTable tableClass)
    {
        LuaFunction funcNew = tableClass.Get<LuaFunction>("New");
        if(funcNew == null ) return null;

        object[] rets = funcNew.Call();
        if(rets.Length != 1) return null;

        LuaComponent cmp = go.AddComponent<LuaComponent>();
        cmp.table = (LuaTable)rets[0];
        cmp.InitLuaFuncitons();
        cmp.CallAwake();
        return cmp.table;
    }

    /// <summary>
    /// 获取lua组件
    /// </summary>
    /// <param name="go"></param>
    /// <param name="table"></param>
    /// <returns></returns>
    public static LuaTable Get(GameObject go, LuaTable table)
    {
        LuaComponent[] cmps = go.GetComponents<LuaComponent>();
        string mat1 = table.ToString();
        foreach (LuaComponent cmp in cmps)
        {
            string mat2 = cmp.table.ToString();
            if (mat1 == mat2)
            {
                return cmp.table;
            }
        }
        return null;
    }

    void InitLuaFuncitons()
    {
        luaAwake = table.Get<UnityAction<LuaTable>>("Awake");
        luaOnEnable = table.Get<UnityAction<LuaTable>>("OnEnable");
        luaStart = table.Get<UnityAction<LuaTable>>("Start");
        luaFixedUpdate = table.Get<UnityAction<LuaTable>>("FixedUpdate");
        luaUpdate = table.Get<UnityAction<LuaTable>>("Update");
        luaLateUpdate = table.Get<UnityAction<LuaTable>>("LateUpdate");
        luaOnDisable = table.Get<UnityAction<LuaTable>>("OnDisable");
        luaDestroy = table.Get<UnityAction<LuaTable>>("OnDestroy");
    }

    void CallAwake()
    {
        if(luaAwake == null) return;
        luaAwake(table);
    }



    void Start()
    {
        if(luaStart  == null) return;
        luaStart(table);
    }

    
}
