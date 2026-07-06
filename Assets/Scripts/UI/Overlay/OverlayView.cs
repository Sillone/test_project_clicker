using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Overlay{
    public class OverlayView{
        public VisualElement Root { get; }

        VisualElement _popUp;
        Label _popUpTitle;
        Label _popUpMessage;
        Button _popUpButton;

        public OverlayView([Inject(Id = "Overlay")] VisualTreeAsset view){
            Root = view.InstatiateWithAbsolute();

            _popUp = Root.Q<VisualElement>("PopUp");
            _popUpButton = _popUp.Q<Button>("OKButton");
            _popUpTitle = _popUp.Q<Label>("Title");
            _popUpMessage = _popUp.Q<Label>("description");

            _popUp.style.display = DisplayStyle.None;
            _popUpButton.clicked += PopUpButtonOnClicked;
        }

        public void ShowPopUp(string title, string message){
            _popUpTitle.text = title;
            _popUpMessage.text = message;
            _popUp.style.display = DisplayStyle.Flex;
        }

        void PopUpButtonOnClicked(){
            _popUp.style.display = DisplayStyle.None;
        }
    }
}