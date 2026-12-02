using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using XLua;

namespace Game.Editor
{
    /// <summary>
    /// 集中管理 xLua 代码生成导出配置，避免 IL2CPP 运行时缺失反射或委托桥接。
    /// 所有 LuaCallCSharp 类型均来自 Game.Core 与 UnityEngine，确保 XLua.Runtime 依赖单向无环。
    /// </summary>
    public static class XLuaGenConfig
    {
        [LuaCallCSharp]
        public static readonly List<Type> LuaCallCSharp = new List<Type>
        {
            typeof(AppPaths),
            typeof(SaveIO),
            typeof(ResourceService),
            typeof(PoolManager),
            typeof(InputService),
            typeof(CameraService),
            typeof(AudioService),
            typeof(VfxService),
            typeof(UIViewBinder),
            typeof(UIRootCanvas),
            typeof(EntityView),
            typeof(EntityViewRegistry),
            typeof(EngineFacade),
            typeof(GameObject),
            typeof(Transform),
            typeof(RectTransform),
            typeof(Vector2),
            typeof(Vector3),
            typeof(Quaternion),
            typeof(Time),
            typeof(Application),
        };

        [CSharpCallLua]
        public static readonly List<Type> CSharpCallLua = new List<Type>
        {
            typeof(Action),
            typeof(Action<float>),
            typeof(Action<int>),
            typeof(Action<string>),
            typeof(Action<bool>),
            typeof(Func<bool>),
        };
    }
}
