using UnityEngine;

namespace CraterGeneratorsMod.Mono.VFX
{
    public class AdjustFarPlaneFORGEN : MonoBehaviour
    {
        public float newFarClipPlane;
        public float transitionDuration;
        public float maxDepthToApply;

        public float requiredAltitudeStart;
        public float requiredAltitudeEnd;
        public float highAltitudeFarClipPlane;

        private float _oldFarClipPlane;
        private Camera _camera;

        private float _changePerSecond;
        private float _currentFarClipPlane;

        public static AdjustFarPlaneFORGEN Main { get; private set; }

        private bool _overriding;
        private float _overrideDistance;

        private void Start()
        {
            Main = this;
            _camera = MainCamera.camera;

            _oldFarClipPlane = _camera.farClipPlane;
            _currentFarClipPlane = _oldFarClipPlane;

            _changePerSecond = Mathf.Abs(newFarClipPlane - _oldFarClipPlane)
                               / transitionDuration;
        }

        private void OnDestroy()
        {
            if (_camera)
                _camera.farClipPlane = _oldFarClipPlane;

            if (Main == this)
                Main = null;
        }

        private void LateUpdate()
        {
            float targetFarClipPlane;

            if (_overriding)
            {
                targetFarClipPlane = _overrideDistance;
            }
            else
            {
                float altitude = Player.main.transform.position.y;

                float altitudeFactor = Mathf.InverseLerp(
                    requiredAltitudeStart,
                    requiredAltitudeEnd,
                    altitude
                );

                targetFarClipPlane = Mathf.Lerp(
                    GetActualFarClipPlane(),
                    highAltitudeFarClipPlane,
                    altitudeFactor
                );
            }

            _currentFarClipPlane = Mathf.MoveTowards(
                _currentFarClipPlane,
                targetFarClipPlane,
                Time.deltaTime * _changePerSecond
            );

            _camera.farClipPlane = _currentFarClipPlane;
        }

        private float GetActualFarClipPlane()
        {
            return Mathf.Lerp(
                newFarClipPlane,
                _oldFarClipPlane,
                Mathf.InverseLerp(
                    0,
                    maxDepthToApply,
                    Ocean.GetDepthOf(_camera.gameObject)
                )
            );
        }

        public void OverrideFarClipPlane(float overrideDistance)
        {
            _overriding = true;
            _overrideDistance = overrideDistance;
        }

        public void StopOverridingFarClipPlane()
        {
            _overriding = false;
        }
    }
}