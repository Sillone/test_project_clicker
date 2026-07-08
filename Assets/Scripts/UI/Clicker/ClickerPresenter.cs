using System.Collections.Generic;
using Core.Model;
using Core.Shared;
using UniRx;
using UnityEngine;

namespace UI.Clicker{
    public class ClickerPresenter : ITabPresenter{
        IClickerView _clickerView;
        IClickerEconomyService _clickerEconomyService;

        public ClickerPresenter(IClickerView clickerView, IClickerEconomyService clickerEconomyService,
            CurrencyModel currencyModel, EnergyModel energyModel){
            _clickerView = clickerView;
            _clickerEconomyService = clickerEconomyService;

            energyModel.Energy.Subscribe(OnEnergyChanged);
            currencyModel.Currency.Subscribe(OnCurrencyChanged);
            _clickerView.OnClick += OnClickButton;
        }

        public void SetVFXTexture(Texture texture){
            _clickerView.SetVFXTexture(texture);
        }

        public KeyValuePair<Vector2, Rect> GetTapButton(){
            return _clickerView.GetTapButton();
        }

        public void Show(){
            _clickerView.Show();
        }

        public void Hide(){
            _clickerView.Hide();
        }

        void OnEnergyChanged(int newValue){
            _clickerView.UpdateEnergy(newValue);
        }

        void OnCurrencyChanged(int newValue){
            _clickerView.UpdateCurrency(newValue);
        }

        void OnClickButton(){
            if (_clickerEconomyService.Collect()) {
                _clickerView.PlayCollectBounce();
            }
        }
    }
}