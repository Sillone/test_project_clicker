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
        public bool IsShown => _root.style.display == DisplayStyle.Flex;
        public UnityAction OnClick { get; set; }

        VisualElement _root;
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
            _root = root.InstantiateFullSize();
            _currency = _root.Q<Label>("Currency");
            _energy = _root.Q<Label>("Energy");
            _tapButton = _root.Q<Button>("ClickerBtn");
            _vfxImage = _root.Q<Image>("vfx-image");

            _tapButton.clicked += TapButtonOnClicked;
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

        public VisualElement GetRoot(){
            return _root;
        }

        public void Show(){
            _root.style.display = DisplayStyle.Flex;
        }

        public void Hide(){
            _root.style.display = DisplayStyle.None;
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

        void SetScale(float value){
            _tapButton.style.scale = new StyleScale(new Scale(new Vector2(value, value)));
        }
    }
}