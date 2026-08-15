using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

[Hotfix]
[LuaCallCSharp]
public class XluaManager : SingletonAutoMono<XluaManager>
{
    private LuaEnv luaEnv = null;
    private bool isInitialized = false;

    #region 生命周期

    #endregion


    public void Init()
    {
        if (isInitialized) return;

        luaEnv = new LuaEnv();
        if (luaEnv == null)
        {
            Debug.LogError("XluaManager: 创建 LuaEnv 失败！");
            return;
        }

        luaEnv.AddLoader(CustomLoader);

        isInitialized = true;
        Debug.Log("XluaManager: LuaEnv 初始化成功");
    }

    public void Dispose()
    {
        if (luaEnv != null)
        {
            luaEnv.Dispose();
            luaEnv = null;
            isInitialized = false;
            Debug.Log("XluaManager: LuaEnv 已释放");
        }
    }

    // ========== 获取 LuaEnv ==========
    public LuaEnv GetLuaEnv()
    {
        if (!isInitialized || luaEnv == null)
        {
            Debug.LogError("XluaManager: LuaEnv 未初始化或已释放");
            return null;
        }
        return luaEnv;
    }

    private bool CheckEnv()
    {
        if (!isInitialized || luaEnv == null)
        {
            Debug.LogError("LuaEnv 未初始化或已释放");
            return false;
        }
        return true;
    }

    public void DoString(string chunk, string chunkName = "chunk")
    {
        if (!CheckEnv()) return;
        try
        {
            luaEnv.DoString(chunk, chunkName);
        }
        catch (Exception e)
        {
            Debug.LogError($"执行 Lua 代码失败: {chunkName}\n{e}");
        }
    }

    public void Require(string moduleName)
    {
        if (!CheckEnv()) return;
        try
        {
            luaEnv.DoString($"require '{moduleName}'", $"require_{moduleName}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Require 模块失败: {moduleName}\n{e}");
        }
    }

    public byte[] CustomLoader(ref string path)
    {

        string[] paths = path.Split('/');
        string fileName = paths[paths.Length - 1];
        #region 没有服务器从本地ab包加载
        // 获取lua脚本
        TextAsset luaScript = ABMgr.GetInstance().LoadRes<TextAsset>("lua", fileName);
        // 返回字节数组
        if (luaScript != null) return luaScript.bytes;
        else
            Debug.Log("MyCustomAssetBundleLoader重定向失败，文件名为：" + fileName);
        #endregion
        return null;
    }
}
