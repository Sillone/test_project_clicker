using Core.Model;
using Core.Services;
using Core.Shared;
using UniRx;
using UnityEngine.UIElements;

namespace UI.Clicker{
    public class ClickerPresenter : ITabPresenter{
        ClickerView _clickerView;
        ClickerEconomyService _clickerEconomyService;

        public ClickerPresenter(ClickerView clickerView, CurrencyModel currencyModel, ClickerEconomyService clickerEconomyService, EnergyModel energyModel){
            _clickerView = clickerView;
            _clickerEconomyService = clickerEconomyService;

            energyModel.Energy.Subscribe(OnEnergyChanged);
            currencyModel.Currency.Subscribe(OnCurrencyChanged);
            _clickerView.OnClick += OnClickButton;
        }

        void OnEnergyChanged(int newValue){
            _clickerView.UpdateCurrency(newValue);
        }
        void OnCurrencyChanged(int newValue){
            _clickerView.UpdateEnergy(newValue);
        }

        void OnClickButton(){
            _clickerEconomyService.Collect();
        }

        public void Show(){
            _clickerView.Show();
        }

        public void Hide(){
            _clickerView.Hide();
        }
    }
}