using UnityEngine.Events;

namespace Core.Shared{
    public interface IClickerView: ITabView{
        public UnityAction OnClick { get; set; }

        public void UpdateCurrency(int newValue);
        public void UpdateEnergy(int newValue);
    }
}