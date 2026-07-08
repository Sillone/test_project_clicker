using UnityEngine.Events;

namespace Core.Shared{
    public interface IClickerEconomyService{
        public UnityAction OnCollect { get; set; }
        public bool Collect();
        public void RegenEnergy();
    }
}