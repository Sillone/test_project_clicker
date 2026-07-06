using Core.Shared;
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
        Button _button;

        public ClickerView([Inject(Id = "ClickerUI")] VisualTreeAsset root){
            Root = root.InstantiateFullSize();
            _currency = Root.Q<Label>("Currency");
            _energy = Root.Q<Label>("Energy");
            _button = Root.Q<Button>("ClickerBtn");

            _button.clicked += () => OnClick?.Invoke();
        }

        public void UpdateCurrency(int newValue){
            _currency.text = newValue.ToString();
        }

        public void UpdateEnergy(int newValue){
            _energy.text = $"Energy {newValue}";
        }

        public void Show(){
            Root.style.display =  DisplayStyle.Flex;
        }

        public void Hide(){
            Root.style.display =  DisplayStyle.None;
        }
    }
}