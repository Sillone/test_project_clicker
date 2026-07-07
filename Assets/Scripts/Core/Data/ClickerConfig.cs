using UnityEngine;

namespace Core.Data{
    [CreateAssetMenu(fileName = "ClickerConfig", menuName = "Configs/ClickerConfig")]
    public class ClickerConfig : ScriptableObject{
        public int TapReward => _tapReward;
        public int TapEnergyCost => _tapEnergyCost;
 
        public float AutoCollectInterval => _autoCollectInterval;
 
        public float EnergyRegenInterval => _energyRegenInterval;
        public int EnergyRegenAmount => _energyRegenAmount;
        public int MaxEnergy => _maxEnergy;

        [Header("Tap")]
        [SerializeField]
        int _tapReward = 1;
        [SerializeField] int _tapEnergyCost = 1;
 
        [Header("Auto Collect")]
        [SerializeField]
        float _autoCollectInterval = 3f;
 
        [Header("Energy")]
        [SerializeField]
        float _energyRegenInterval = 10f;
        [SerializeField] int _energyRegenAmount = 10;
        [SerializeField] int _maxEnergy = 1000;
    }
}