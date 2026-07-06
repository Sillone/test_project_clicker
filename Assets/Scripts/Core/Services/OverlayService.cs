using UI.Overlay;

namespace Core.Services{
    public class OverlayService : IPopUpService{
        OverlayPresenter _overlayPresenter;

        public OverlayService(OverlayPresenter overlayPresenter){
            _overlayPresenter = overlayPresenter;
        }

        public void ShowPopUp(PopUpContent content){
            _overlayPresenter.ShowPopUp(content);
        }
    }

    public interface IPopUpService{
        public void ShowPopUp(PopUpContent content);
    }
}