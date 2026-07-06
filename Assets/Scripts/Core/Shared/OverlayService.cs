using UI.Overlay;

namespace Core.Shared{
    public class OverlayService : IPopUpService{
        OverlayPresenter _overlayPresenter;

        public OverlayService(OverlayPresenter overlayPresenter){
            _overlayPresenter = overlayPresenter;
        }

        public void ShowPopUp(PopUpContent content){
            _overlayPresenter.ShowPopUp(content);
        }

        public void HidePopUp(){
            _overlayPresenter.HidePopUp();
        }
    }
}