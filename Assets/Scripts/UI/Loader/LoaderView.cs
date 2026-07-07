using DG.Tweening;
using UnityEngine.UIElements;
using Utils;

namespace UI.Loader{
    public class LoaderView{
        const float SpinDuration = 1f;

        readonly VisualElement _root;
        readonly Image _icon;

        Tween _rotateTween;

        public LoaderView(VisualTreeAsset template){
            _root = template.InstantiateFullSize();
            _icon = _root.Q<Image>("loader-icon");
        }

        public void AttachTo(VisualElement parent){
            _root.RemoveFromHierarchy();
            parent.Add(_root);
            StartSpin();
        }

        public void Detach(){
            StopSpin();
            _root.RemoveFromHierarchy();
        }

        void StartSpin(){
            StopSpin();
            _rotateTween = DOTween.To(
                    () => 0f,
                    angle => _icon.style.rotate = new StyleRotate(new Rotate(angle)),
                    360f,
                    SpinDuration)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart);
        }

        void StopSpin(){
            _rotateTween?.Kill();
            _rotateTween = null;
        }
    }
}