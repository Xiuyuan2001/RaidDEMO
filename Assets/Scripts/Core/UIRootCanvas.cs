using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Core
{
    /// <summary>
    /// 全局 UI 根画布与层级管理器，提供 HUD、Window、Popup、Toast 四个固定渲染层级。
    /// </summary>
    public sealed class UIRootCanvas
    {
        private static readonly string[] DefaultLayers = { "HUD", "Window", "Popup", "Toast" };

        private readonly Dictionary<string, RectTransform> _layers = new Dictionary<string, RectTransform>();
        private GameObject _rootGo;

        public void EnsureInitialized()
        {
            if (_rootGo != null)
            {
                return;
            }

            _rootGo = new GameObject("[UIRoot]");
            if (Application.isPlaying)
            {
                UnityEngine.Object.DontDestroyOnLoad(_rootGo);
            }

            Canvas canvas = _rootGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            CanvasScaler scaler = _rootGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            _rootGo.AddComponent<GraphicRaycaster>();

            for (int i = 0; i < DefaultLayers.Length; i++)
            {
                string layerName = DefaultLayers[i];
                var layerGo = new GameObject(layerName, typeof(RectTransform));
                RectTransform rect = layerGo.GetComponent<RectTransform>();
                rect.SetParent(_rootGo.transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                _layers[layerName] = rect;
            }
        }

        public RectTransform GetLayerRoot(string layerName)
        {
            EnsureInitialized();
            if (string.IsNullOrEmpty(layerName) || !_layers.TryGetValue(layerName, out RectTransform root))
            {
                return _layers["Window"];
            }

            return root;
        }

        public void Dispose()
        {
            _layers.Clear();
            if (_rootGo != null)
            {
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(_rootGo);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(_rootGo);
                }

                _rootGo = null;
            }
        }
    }
}
