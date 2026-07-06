using UniRx;

namespace Core.Model{
    public class CurrencyModel{
        readonly ReactiveProperty<int> _currency;
        public IReadOnlyReactiveProperty<int> Currency => _currency;

        public CurrencyModel(){
            _currency = new ReactiveProperty<int>();
        }

        public void Add(int amount){
            _currency.Value += amount;
        }
    }
}