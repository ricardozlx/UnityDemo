using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

[Hotfix]
[LuaCallCSharp]
public class XluaManager : SingletonAutoMono<XluaManager>
{
    LuaEnv luaEnv = null;


    public LuaEnv GetLuaEnv()
    {
        return luaEnv;
    }

    void Init()
    {
        luaEnv = new LuaEnv();
        if (luaEnv == null)
        {
            Debug.LogError("InitLuaEnv Fail!");
        }
        else
        {
            luaEnv.AddLoader(CustomLoader);
        }
    }

    public byte[] CustomLoader(ref string path)
    {
        return null;
    }
}
