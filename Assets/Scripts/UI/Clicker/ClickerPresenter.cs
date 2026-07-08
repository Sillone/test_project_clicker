using System.Collections.Generic;
using Core.Model;
using Core.Services;
using Core.Shared;
using UniRx;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Clicker{
    public class ClickerPresenter : ITabPresenter{
        ClickerView _clickerView;
        ClickerEconomyService _clickerEconomyService;

        public ClickerPresenter(ClickerView clickerView, CurrencyModel currencyModel,
            ClickerEconomyService clickerEconomyService, EnergyModel energyModel){
            _clickerView = clickerView;
            _clickerEconomyService = clickerEconomyService;

            energyModel.Energy.Subscribe(OnEnergyChanged);
            currencyModel.Currency.Subscribe(OnCurrencyChanged);
            _clickerView.OnClick += OnClickButton;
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

        public void SetVFXTexture(Texture texture){
            _clickerView.SetVFXTexture(texture);
        }

        public KeyValuePair<Vector2,Rect> GetTapButton(){
            return _clickerView.GetTapButton();
        }

        public void Show(){
            _clickerView.Show();
        }

        public void Hide(){
            _clickerView.Hide();
        }
    }
}