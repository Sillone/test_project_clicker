using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Core.Shared{
    public interface IClickerView: ITabView{
        public UnityAction OnClick { get; set; }
        public KeyValuePair<Vector2,Rect> GetTapButton();
        public void SetVFXTexture(Texture texture);
        public void PlayCollectBounce();
        public void UpdateCurrency(int newValue);
        public void UpdateEnergy(int newValue);
    }
}