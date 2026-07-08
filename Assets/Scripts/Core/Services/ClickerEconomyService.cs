using Core.Data;
using Core.Model;
using Core.Shared;
using UnityEngine.Events;
using Zenject;

namespace Core.Services{
    public class ClickerEconomyService : IClickerEconomyService{
        public UnityAction OnCollect { get; set; }

        ClickerConfig _config;
        EnergyModel _energyModel;
        CurrencyModel _currencyModel;

        public ClickerEconomyService(EnergyModel energyModel, CurrencyModel currencyModel, [Inject(Id = "Config")]ClickerConfig config){
            _energyModel = energyModel;
            _currencyModel = currencyModel;
            _config = config;
        }

       

        public bool Collect(){
            if (!_energyModel.TrySpend(_config.TapEnergyCost)) {
                return false;
            }
            
            _currencyModel.Add(_config.TapReward);
            OnCollect?.Invoke();
            return true;
        }

        public void RegenEnergy(){
            _energyModel.Add(_config.EnergyRegenAmount);
        }
    }
}