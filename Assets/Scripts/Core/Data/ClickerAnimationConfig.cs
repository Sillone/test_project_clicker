using UnityEngine;

namespace Core.Data{
    [CreateAssetMenu(fileName = "ClickerAnimationConfig", menuName = "Configs/ClickerAnimationConfig")]
    public class ClickerAnimationConfig : ScriptableObject{
        [SerializeField] float _pressScale = 0.95f;
        [SerializeField] float _pressDuration = 0.08f;
        [SerializeField] float BouncePunchScale1 = 1.15f;
        [SerializeField] float BounceDuration1 = 0.2f;

        public float PressScale => _pressScale;

        public float PressDuration => _pressDuration;

        public float BouncePunchScale => BouncePunchScale1;

        public float BounceDuration => BounceDuration1;
    }
}