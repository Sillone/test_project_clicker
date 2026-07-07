namespace Core.Shared{
    public interface IOverlayView{
        public void Show(string title, string message);
        public void Hide();
    }
}