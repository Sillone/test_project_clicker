using Core.Shared;
using UnityEditor.Search;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace UI.Clicker{
    public interface IClickerView: ITabView{
        public UnityAction OnClick { get; set; }

        public void UpdateCurrency(int newValue);
        public void UpdateEnergy(int newValue);
    }
}