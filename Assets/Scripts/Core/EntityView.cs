using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 实体场景表现组件：挂载在玩家与可交互物预制体根节点上，
    /// 统一封装 CharacterController 贴地碰撞移动、朝向旋转、高亮材质切换与多状态节点切换。
    /// 仅负责纯引擎表现与物理移动，不承载任何玩法规则。
    /// </summary>
    public sealed class EntityView : MonoBehaviour
    {
        /// <summary>
        /// 实体视觉状态与对应场景节点的映射项（例如 closed/opened、off/on、active/collected）。
        /// </summary>
        [Serializable]
        public struct VisualStateEntry
        {
            public string stateName;
            public GameObject target;
        }

        [Header("移动与物理")]
        [SerializeField]
        private CharacterController characterController;

        [SerializeField]
        private float gravity = -20f;

        [Header("交互高亮表现")]
        [SerializeField]
        private Renderer[] highlightRenderers;

        [SerializeField]
        private Material highlightMaterial;

        [SerializeField]
        private GameObject highlightRingObject;

        [Header("状态表现节点")]
        [SerializeField]
        private List<VisualStateEntry> visualStates = new List<VisualStateEntry>();

        private readonly Dictionary<Renderer, Material[]> _originalMaterials = new Dictionary<Renderer, Material[]>();
        private bool _materialsCached;
        private bool _isHighlighted;
        private float _verticalVelocity;

        public int EntityId { get; private set; }

        /// <summary>
        /// 绑定所属逻辑实体 ID，并重置运行态临时缓存。
        /// </summary>
        public void BindEntity(int entityId)
        {
            EntityId = entityId;
            _verticalVelocity = 0f;
            EnsureInitialized();
        }

        /// <summary>
        /// 供编辑器资源生成器初始化序列化配置，避免硬编码路径或运行时动态查找。
        /// </summary>
        public void ConfigureVisuals(
            CharacterController controller,
            Renderer[] renderers,
            Material highlightMat,
            GameObject ringObject,
            List<VisualStateEntry> stateEntries)
        {
            characterController = controller;
            highlightRenderers = renderers;
            highlightMaterial = highlightMat;
            highlightRingObject = ringObject;
            visualStates = stateEntries ?? new List<VisualStateEntry>();
        }

        /// <summary>
        /// 执行水平位移与重力贴地碰撞移动，返回移动后的世界坐标。
        /// </summary>
        public Vector3 MoveHorizontal(float dx, float dz, float dt)
        {
            EnsureInitialized();

            if (characterController != null && characterController.enabled)
            {
                if (characterController.isGrounded && _verticalVelocity < 0f)
                {
                    // 保持轻微向下的贴地速度，防止斜坡或地面微起伏引起 isGrounded 抖动
                    _verticalVelocity = -2f;
                }
                else
                {
                    _verticalVelocity += gravity * Mathf.Max(0f, dt);
                }

                Vector3 motion = new Vector3(dx, _verticalVelocity * Mathf.Max(0f, dt), dz);
                characterController.Move(motion);
                return transform.position;
            }

            Vector3 nextPos = transform.position + new Vector3(dx, 0f, dz);
            transform.position = nextPos;
            return nextPos;
        }

        /// <summary>
        /// 瞬时设置世界坐标；若存在 CharacterController，先临时禁用再赋值以避免位置被内部状态覆盖。
        /// </summary>
        public void SetPosition(Vector3 position)
        {
            EnsureInitialized();

            if (characterController != null && characterController.enabled)
            {
                characterController.enabled = false;
                transform.position = position;
                characterController.enabled = true;
            }
            else
            {
                transform.position = position;
            }

            _verticalVelocity = 0f;
        }

        /// <summary>
        /// 设置实体绕 Y 轴的朝向角（角度制）。
        /// </summary>
        public void SetYaw(float yawDegrees)
        {
            transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
        }

        /// <summary>
        /// 切换交互高亮表现（原材质与高亮材质替换 + 地面指示环显隐）。
        /// </summary>
        public void SetHighlighted(bool highlighted)
        {
            EnsureInitialized();

            if (_isHighlighted == highlighted)
            {
                return;
            }

            _isHighlighted = highlighted;
            CacheOriginalMaterials();

            if (highlightMaterial != null && highlightRenderers != null)
            {
                for (int i = 0; i < highlightRenderers.Length; i++)
                {
                    Renderer rend = highlightRenderers[i];
                    if (rend == null)
                    {
                        continue;
                    }

                    if (highlighted)
                    {
                        int count = rend.sharedMaterials.Length;
                        var mats = new Material[count];
                        for (int m = 0; m < count; m++)
                        {
                            mats[m] = highlightMaterial;
                        }

                        rend.sharedMaterials = mats;
                    }
                    else if (_originalMaterials.TryGetValue(rend, out Material[] origin))
                    {
                        rend.sharedMaterials = origin;
                    }
                }
            }

            if (highlightRingObject != null)
            {
                highlightRingObject.SetActive(highlighted);
            }
        }

        /// <summary>
        /// 根据逻辑状态名切换对应状态节点显隐（匹配项显示，其余已登记状态节点隐藏）。
        /// </summary>
        public void SetVisualState(string stateName)
        {
            if (visualStates == null || visualStates.Count == 0 || string.IsNullOrEmpty(stateName))
            {
                return;
            }

            for (int i = 0; i < visualStates.Count; i++)
            {
                VisualStateEntry entry = visualStates[i];
                if (entry.target != null)
                {
                    bool matched = string.Equals(entry.stateName, stateName, StringComparison.Ordinal);
                    entry.target.SetActive(matched);
                }
            }
        }

        private void EnsureInitialized()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }
        }

        private void CacheOriginalMaterials()
        {
            if (_materialsCached)
            {
                return;
            }

            _materialsCached = true;
            _originalMaterials.Clear();

            if (highlightRenderers == null || highlightRenderers.Length == 0)
            {
                // 若预制体未显式指定高亮网格，则自动收集子节点中非高亮环的 Renderer
                Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
                var collected = new List<Renderer>(allRenderers.Length);
                for (int i = 0; i < allRenderers.Length; i++)
                {
                    Renderer r = allRenderers[i];
                    if (r != null && (highlightRingObject == null || !r.transform.IsChildOf(highlightRingObject.transform)))
                    {
                        collected.Add(r);
                    }
                }

                highlightRenderers = collected.ToArray();
            }

            for (int i = 0; i < highlightRenderers.Length; i++)
            {
                Renderer rend = highlightRenderers[i];
                if (rend != null && !_originalMaterials.ContainsKey(rend))
                {
                    _originalMaterials[rend] = rend.sharedMaterials;
                }
            }
        }
    }
}
