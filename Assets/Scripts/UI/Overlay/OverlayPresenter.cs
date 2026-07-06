namespace UI.Overlay{
    public class OverlayPresenter{
        OverlayView _view;

        public OverlayPresenter(OverlayView view){
            _view = view;
        }

        public void ShowPopUp(PopUpContent content){
            _view.ShowPopUp(content.Title,content.Message);
        }
    }
}