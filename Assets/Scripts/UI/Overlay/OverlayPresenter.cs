using Core.Shared;

namespace UI.Overlay{
    public class OverlayPresenter : IOverlayPresenter{
        IOverlayView _view;

        public OverlayPresenter(IOverlayView view){
            _view = view;
        }

        public void ShowPopUp(PopUpContent content){
            _view.ShowPopUp(content.Title,content.Message);
        }

        public void HidePopUp(){
            _view.Hide();
        }
    }
}