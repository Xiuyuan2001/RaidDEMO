using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 2.5D 俯视角输入采样服务，统一封装移动轴、鼠标地面瞄准点与核心按键状态。
    /// </summary>
    public sealed class InputService
    {
        public Vector2 GetMoveAxis()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");
            var axis = new Vector2(x, y);
            if (axis.sqrMagnitude > 1f)
            {
                axis.Normalize();
            }

            return axis;
        }

        /// <summary>
        /// 将鼠标屏幕坐标投射到指定高度的水平平面，返回世界瞄准点。
        /// </summary>
        public bool TryGetAimWorldPoint(Camera camera, float groundY, out Vector3 worldPoint)
        {
            worldPoint = Vector3.zero;
            Camera activeCam = camera != null ? camera : Camera.main;
            if (activeCam == null)
            {
                return false;
            }

            Ray ray = activeCam.ScreenPointToRay(Input.mousePosition);
            var groundPlane = new Plane(Vector3.up, new Vector3(0f, groundY, 0f));
            if (groundPlane.Raycast(ray, out float enter))
            {
                worldPoint = ray.GetPoint(enter);
                return true;
            }

            return false;
        }

        public bool IsFireHeld() => Input.GetMouseButton(0);
        public bool IsFireDown() => Input.GetMouseButtonDown(0);
        public bool IsReloadDown() => Input.GetKeyDown(KeyCode.R);
        public bool IsInteractDown() => Input.GetKeyDown(KeyCode.F);
        public bool IsInteractHeld() => Input.GetKey(KeyCode.F);
        public bool IsInventoryToggleDown() => Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.I);
        public bool IsSprintHeld() => Input.GetKey(KeyCode.LeftShift);
    }
}
