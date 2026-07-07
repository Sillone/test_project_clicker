using Core.Data;
using UniRx;
using UnityEngine;
using Zenject;

namespace Core.Model{
    public class EnergyModel{
        readonly ReactiveProperty<int> _energy;
        public IReadOnlyReactiveProperty<int> Energy => _energy;
       
        ClickerConfig _config;

        public EnergyModel([Inject(Id = "Config")]ClickerConfig config){
            _config = config;
            _energy = new ReactiveProperty<int>();

            _energy.Value = _config.MaxEnergy;
        }

        public void Add(int amount){
            _energy.Value = Validate(_energy.Value + amount);
        }

        public bool TrySpend(int amount){
            if (_energy.Value < amount) {
                return false;
            }

            _energy.Value = Validate(_energy.Value - amount);
            
            return true;
        }

        int Validate(int newValue){
           return Mathf.Clamp(newValue, 0, _config.MaxEnergy);
        }
    }
}