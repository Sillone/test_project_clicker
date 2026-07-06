using Core.Shared;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Overlay{
    public class OverlayView : IOverlayView{
        public VisualElement Root { get; }

        VisualElement _popUp;
        Label _popUpTitle;
        Label _popUpMessage;
        Button _popUpButton;

        public OverlayView([Inject(Id = "OverlayUI")] VisualTreeAsset view){
            Root = view.InstatiateWithAbsolute();

            _popUp = Root.Q<VisualElement>("PopUp");
            _popUpButton = _popUp.Q<Button>("OKButton");
            _popUpTitle = _popUp.Q<Label>("Title");
            _popUpMessage = _popUp.Q<Label>("description");

            _popUp.style.display = DisplayStyle.None;
            _popUpButton.clicked += PopUpButtonOnClicked;
        }

        public void Show(string title, string message){
            _popUpTitle.text = title;
            _popUpMessage.text = message;
            _popUp.style.display = DisplayStyle.Flex;
        }

        public void Hide(){
            _popUp.style.display = DisplayStyle.None;
        }

        void PopUpButtonOnClicked(){
            Hide();
        }
    }
}