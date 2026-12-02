using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Core
{
    /// <summary>
    /// UI 预制体控件绑定器：在编辑器中序列化控件键值，Lua 打开界面后直接按名获取并操作，
    /// 避免运行时遍历层级树，同时把 UGUI 类型操作收敛在 Game.Core 内以保持 XLua.Runtime 单向无环依赖。
    /// </summary>
    public sealed class UIViewBinder : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public string key;
            public UnityEngine.Object target;
        }

        // key = ui name，target = 绑定的 GameObject 或 Component
        // lua侧通过 UIViewBinder 直接获取 UI prefab 的内容
        [SerializeField]
        private List<Entry> entries = new List<Entry>();
        

        private Dictionary<string, UnityEngine.Object> _cache;
        private readonly Dictionary<string, (Button button, UnityAction listener)> _clickBindings =
            new Dictionary<string, (Button, UnityAction)>();

        private void EnsureCache()
        {
            if (_cache != null)
            {
                return;
            }

            _cache = new Dictionary<string, UnityEngine.Object>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
            {
                Entry e = entries[i];
                if (!string.IsNullOrEmpty(e.key) && e.target != null)
                {
                    _cache[e.key] = e.target;
                }
            }
        }

        /// <summary>
        /// 供编辑器预制体生成器写入序列化控件映射表。
        /// </summary>
        public void SetEntries(List<Entry> serializedEntries)
        {
            entries = serializedEntries ?? new List<Entry>();
            _cache = null;
        }

        /// <summary>
        /// 运行时动态注册绑定项，便于代码构建测试界面或动态挂载控件。
        /// </summary>
        public void Bind(string key, UnityEngine.Object target)
        {
            if (string.IsNullOrEmpty(key) || target == null)
            {
                return;
            }

            EnsureCache();
            _cache[key] = target;
        }

        public bool HasKey(string key)
        {
            EnsureCache();
            return !string.IsNullOrEmpty(key) && _cache.ContainsKey(key);
        }

        public UnityEngine.Object GetObject(string key)
        {
            EnsureCache();
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            _cache.TryGetValue(key, out UnityEngine.Object target);
            return target;
        }

        public GameObject GetGameObject(string key)
        {
            UnityEngine.Object obj = GetObject(key);
            if (obj is GameObject go)
            {
                return go;
            }

            if (obj is Component comp)
            {
                return comp.gameObject;
            }

            return null;
        }

        /// <summary>
        /// 统一切换绑定节点的显隐状态。
        /// </summary>
        public void SetActive(string key, bool visible)
        {
            GameObject go = GetGameObject(key);
            if (go != null && go.activeSelf != visible)
            {
                go.SetActive(visible);
            }
        }

        /// <summary>
        /// 统一设置绑定 Text 控件的显示文案。
        /// </summary>
        public void SetText(string key, string content)
        {
            Text label = ResolveComponent<Text>(key);
            if (label != null)
            {
                label.text = content ?? string.Empty;
            }
        }

        /// <summary>
        /// 统一设置绑定 Filled Image 进度条的填充比例（自动钳制在 0~1）。
        /// </summary>
        public void SetFillAmount(string key, float ratio)
        {
            Image img = ResolveComponent<Image>(key);
            if (img != null)
            {
                img.fillAmount = Mathf.Clamp01(ratio);
            }
        }

        /// <summary>
        /// 绑定按钮点击回调；若同 key 已绑定旧回调会先解绑，防止重复触发与委托泄漏。
        /// </summary>
        public void BindClick(string key, Action callback)
        {
            UnbindClick(key);
            if (callback == null)
            {
                return;
            }

            Button btn = ResolveComponent<Button>(key);
            if (btn == null)
            {
                return;
            }

            UnityAction listener = () => callback();
            btn.onClick.AddListener(listener);
            _clickBindings[key] = (btn, listener);
        }

        /// <summary>
        /// 解除单个按钮的点击回调绑定。
        /// </summary>
        public void UnbindClick(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            if (_clickBindings.TryGetValue(key, out var binding))
            {
                if (binding.button != null && binding.listener != null)
                {
                    binding.button.onClick.RemoveListener(binding.listener);
                }

                _clickBindings.Remove(key);
            }
        }

        /// <summary>
        /// 清理全部按钮点击委托引用，确保界面关闭或销毁时不残留 Lua DelegateBridge。
        /// </summary>
        public void ClearClicks()
        {
            foreach (var kv in _clickBindings)
            {
                if (kv.Value.button != null && kv.Value.listener != null)
                {
                    kv.Value.button.onClick.RemoveListener(kv.Value.listener);
                }
            }

            _clickBindings.Clear();
        }

        private T ResolveComponent<T>(string key) where T : Component
        {
            UnityEngine.Object obj = GetObject(key);
            if (obj is T direct)
            {
                return direct;
            }

            if (obj is GameObject go)
            {
                return go.GetComponent<T>();
            }

            if (obj is Component comp)
            {
                return comp.GetComponent<T>();
            }

            return null;
        }

        private void OnDestroy()
        {
            ClearClicks();
        }
    }
}
