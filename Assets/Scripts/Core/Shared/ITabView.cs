using UnityEngine.UIElements;

namespace Core.Shared{
    public interface ITabView{
        public bool IsShown { get; }
        public VisualElement GetRoot();
        public void Show();
        public void Hide();
    }
}