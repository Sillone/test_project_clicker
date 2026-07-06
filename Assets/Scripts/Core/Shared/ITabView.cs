using UnityEngine.UIElements;

namespace Core.Shared{
    public interface ITabView{
        public VisualElement Root { get; }
        public void Show();
        public void Hide();
    }
}