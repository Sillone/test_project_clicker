using UI.Overlay;

namespace Core.Shared{
    public interface IOverlayPresenter{
        public void ShowPopUp(PopUpContent content);
        public void HidePopUp();
    }
}