namespace Core.Shared{
    public interface IOverlayView : ITabView{
        public void ShowPopUp(string title, string message);
        public void Hide();
    }
}