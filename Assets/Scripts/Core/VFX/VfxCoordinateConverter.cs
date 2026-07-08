using UnityEngine;
using UnityEngine.UIElements;

namespace Core.VFX{
    public class VfxCoordinateConverter{
        private readonly Camera _vfxCamera;
        private readonly float _planeDistance;

        public VfxCoordinateConverter(Camera vfxCamera, float planeDistance){
            _vfxCamera = vfxCamera;
            _planeDistance = planeDistance;
        }

        public Vector3 ToWorldPoint(Vector2 panelPoint, Rect sourceRect)
        {
            float u = Mathf.InverseLerp(sourceRect.xMin, sourceRect.xMax, panelPoint.x);
            float v = Mathf.InverseLerp(sourceRect.yMin, sourceRect.yMax, panelPoint.y);

            float halfHeight = _vfxCamera.orthographicSize;
            float halfWidth = halfHeight * _vfxCamera.aspect;

            return new Vector3(
                Mathf.Lerp(-halfWidth, halfWidth, u),
                Mathf.Lerp(halfHeight, -halfHeight, v),
                0f);
        }

        public Vector2 ToPanelPoint(VisualElement element){
            return element.worldBound.center;
        }
    }
}