using System.Collections.Generic;
using Core.Data;
using Core.Shared;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Clicker{
    public class ClickerView : IClickerView{
        public VisualElement Root { get; }
        public UnityAction OnClick { get; set; }

        Label _currency;
        Label _energy;
        Button _tapButton;
        Image _vfxImage;

        Tween _pressTween;
        Tween _bounceTween;
        ClickerAnimationConfig _animationConfig;

        public ClickerView([Inject(Id = "ClickerUI")] VisualTreeAsset root,
            [Inject(Id = "ClickerAnimationConfig")] ClickerAnimationConfig animationConfig){
            _animationConfig = animationConfig;
            Root = root.InstantiateFullSize();
            _currency = Root.Q<Label>("Currency");
            _energy = Root.Q<Label>("Energy");
            _tapButton = Root.Q<Button>("ClickerBtn");
            _vfxImage = Root.Q<Image>("vfx-image");

            _tapButton.clicked += TapButtonOnClicked;
        }

        void TapButtonOnClicked(){
            PlayPressFeedback();
            OnClick?.Invoke();
        }

        void PlayPressFeedback(){
            _pressTween?.Kill();

            _pressTween = DOTween.Sequence()
                .Append(DOTween.To(() => 1f, v => SetScale(v), _animationConfig.PressScale,
                    _animationConfig.PressDuration))
                .Append(DOTween.To(() => _animationConfig.PressScale, v => SetScale(v), 1f,
                    _animationConfig.PressDuration));

        }

        public void PlayCollectBounce(){
            _bounceTween?.Kill();
            _tapButton.style.scale = new StyleScale(new Scale(Vector2.one));

            _bounceTween = DOTween.Sequence()
                .Append(DOTween
                    .To(() => 1f, v => SetScale(v), _animationConfig.BouncePunchScale,
                        _animationConfig.BounceDuration * 0.5f).SetEase(Ease.OutQuad))
                .Append(DOTween.To(() => _animationConfig.BouncePunchScale, v => SetScale(v), 1f,
                    _animationConfig.BounceDuration * 0.5f).SetEase(Ease.InQuad));
        }

        private void SetScale(float value){
            _tapButton.style.scale = new StyleScale(new Scale(new Vector2(value, value)));
        }

        public void SetVFXTexture(Texture texture){
            _vfxImage.image = texture;
        }

        public KeyValuePair<Vector2, Rect> GetTapButton(){
            var vfxRect = _vfxImage.worldBound;
            var point = _tapButton.worldBound.center;

            return new KeyValuePair<Vector2, Rect>(point, vfxRect);
        }

        public void UpdateCurrency(int newValue){
            _currency.text = newValue.ToString();
        }

        public void UpdateEnergy(int newValue){
            _energy.text = $"Energy {newValue}";
        }

        public void Show(){
            Root.style.display = DisplayStyle.Flex;
        }

        public void Hide(){
            Root.style.display = DisplayStyle.None;
        }
    }
}