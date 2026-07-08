using System.Collections.Generic;
using Core.Shared;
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

        public ClickerView([Inject(Id = "ClickerUI")] VisualTreeAsset root){
            Root = root.InstantiateFullSize();
            _currency = Root.Q<Label>("Currency");
            _energy = Root.Q<Label>("Energy");
            _tapButton = Root.Q<Button>("ClickerBtn");
            _vfxImage = Root.Q<Image>("vfx-image");

            _tapButton.clicked += () => OnClick?.Invoke();
        }

        public void SetVFXTexture(Texture texture){
            _vfxImage.image = texture;
        }
        public  KeyValuePair<Vector2,Rect> GetTapButton(){
            Rect vfxRect = _vfxImage.worldBound;
            Vector2 point = _tapButton.worldBound.center;
           
            return new KeyValuePair<Vector2,Rect>(point,vfxRect);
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