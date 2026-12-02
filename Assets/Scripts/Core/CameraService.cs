using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 2.5D 俯视角相机控制服务，支持固定倾角跟随、去耦合平滑前瞻偏移与震屏反馈。
    /// </summary>
    public sealed class CameraService
    {
        private Camera _camera;
        private Transform _followTarget;
        private Vector3 _offset = new Vector3(0f, 14f, -10f);
        private float _followSmoothness = 10f;
        private float _lookAheadSmoothness = 6f;
        private Vector3 _targetLookAheadOffset = Vector3.zero;
        private Vector3 _smoothedLookAheadOffset = Vector3.zero;
        private float _shakeIntensity;
        private float _shakeRemaining;

        public void BindCamera(Camera cam)
        {
            _camera = cam;
            ApplyFixedRotation();
        }

        /// <summary>
        /// 切换场景后重新查找并绑定当前活动主相机。
        /// </summary>
        public Camera BindMainCamera()
        {
            _camera = Camera.main;
            _smoothedLookAheadOffset = Vector3.zero;
            _targetLookAheadOffset = Vector3.zero;
            ApplyFixedRotation();
            return _camera;
        }

        public void SetFollowTarget(Transform target)
        {
            _followTarget = target;
            _smoothedLookAheadOffset = Vector3.zero;
            _targetLookAheadOffset = Vector3.zero;

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            // 绑定目标时立即对齐初始位置与固定俯视倾角，避免首帧视角大跨度拉扯
            if (_camera != null && _followTarget != null)
            {
                _camera.transform.position = _followTarget.position + _offset;
                ApplyFixedRotation();
            }
        }

        public void SetOffset(Vector3 offset)
        {
            _offset = offset;
            ApplyFixedRotation();
        }

        public void SetFollowSmoothness(float smoothness)
        {
            _followSmoothness = Mathf.Max(0.1f, smoothness);
        }

        /// <summary>
        /// 基于鼠标相对屏幕中心的归一化偏移计算前瞻目标，
        /// 完全脱离地面射线交点与相机当前位置，彻底切断“相机偏移 -> 射线落点偏移 -> 相机抖动”的正反馈环。
        /// </summary>
        public void SetAimLookAhead(Vector3 aimWorldPoint, float maxDistance)
        {
            if (_followTarget == null || maxDistance <= 0f)
            {
                _targetLookAheadOffset = Vector3.zero;
                return;
            }

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_camera == null || Screen.width <= 0 || Screen.height <= 0)
            {
                _targetLookAheadOffset = Vector3.zero;
                return;
            }

            float nx = Mathf.Clamp((Input.mousePosition.x / Screen.width - 0.5f) * 2f, -1f, 1f);
            float ny = Mathf.Clamp((Input.mousePosition.y / Screen.height - 0.5f) * 2f, -1f, 1f);
            Vector2 screenOffset = Vector2.ClampMagnitude(new Vector2(nx, ny), 1f);

            const float deadZone = 0.06f;
            float mag = screenOffset.magnitude;
            if (mag <= deadZone)
            {
                _targetLookAheadOffset = Vector3.zero;
                return;
            }

            float scaled = (mag - deadZone) / (1f - deadZone);
            Vector2 dir = screenOffset / mag;

            Vector3 camForward = _camera.transform.forward;
            camForward.y = 0f;
            camForward = camForward.sqrMagnitude > 0.0001f ? camForward.normalized : Vector3.forward;

            Vector3 camRight = _camera.transform.right;
            camRight.y = 0f;
            camRight = camRight.sqrMagnitude > 0.0001f ? camRight.normalized : Vector3.right;

            _targetLookAheadOffset = (camRight * dir.x + camForward * dir.y) * (scaled * maxDistance);
        }

        public void AddShake(float intensity, float duration)
        {
            if (intensity <= 0f || duration <= 0f)
            {
                return;
            }

            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeRemaining = Mathf.Max(_shakeRemaining, duration);
        }

        public void TickLateUpdate(float dt)
        {
            if (_camera == null)
            {
                _camera = Camera.main;
                ApplyFixedRotation();
            }

            if (_camera == null || _followTarget == null)
            {
                return;
            }

            float safeDt = Mathf.Max(0f, dt);

            // 对前瞻偏移独立做平滑阻尼，避免鼠标快速切换方向时产生突兀拉扯
            float lookAheadAlpha = 1f - Mathf.Exp(-_lookAheadSmoothness * safeDt);
            _smoothedLookAheadOffset = Vector3.Lerp(_smoothedLookAheadOffset, _targetLookAheadOffset, lookAheadAlpha);

            Vector3 desiredPos = _followTarget.position + _offset + _smoothedLookAheadOffset;
            float followAlpha = 1f - Mathf.Exp(-_followSmoothness * safeDt);
            Vector3 nextPos = Vector3.Lerp(_camera.transform.position, desiredPos, followAlpha);

            if (_shakeRemaining > 0f)
            {
                _shakeRemaining -= safeDt;
                Vector2 jitter = Random.insideUnitCircle * _shakeIntensity;
                nextPos.x += jitter.x;
                nextPos.z += jitter.y;
                if (_shakeRemaining <= 0f)
                {
                    _shakeIntensity = 0f;
                }
            }

            // 仅做平移跟随并保持固定俯视倾角，严禁每帧用 LookAt 随前瞻偏移扭转相机旋转
            _camera.transform.position = nextPos;
            ApplyFixedRotation();
        }

        private void ApplyFixedRotation()
        {
            if (_camera != null && _offset.sqrMagnitude > 0.0001f)
            {
                _camera.transform.rotation = Quaternion.LookRotation(-_offset.normalized, Vector3.up);
            }
        }
    }
}
