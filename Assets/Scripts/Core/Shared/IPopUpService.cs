using UI.Overlay;

namespace Core.Shared{
    public interface IPopUpService{
        public void ShowPopUp(PopUpContent content);
        public void HidePopUp();
    }
}