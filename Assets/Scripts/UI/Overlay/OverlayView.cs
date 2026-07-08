using Core.Shared;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Overlay{
    public class OverlayView : IOverlayView{
        public bool IsShown => _root.style.display == DisplayStyle.Flex;

        VisualElement _root;
        VisualElement _overlay;
        VisualElement _popUp;
        Label _popUpTitle;
        Label _popUpMessage;
        Button _popUpButton;

        public OverlayView([Inject(Id = "OverlayUI")] VisualTreeAsset view){
            _root = view.InstatiateWithAbsolute();
            _root.pickingMode = PickingMode.Ignore;

            _overlay = _root.Q<VisualElement>("Overlay");
            _popUp = _root.Q<VisualElement>("PopUp");
            _popUpButton = _popUp.Q<Button>("OKButton");
            _popUpTitle = _popUp.Q<Label>("Title");
            _popUpMessage = _popUp.Q<Label>("description");

            _popUp.style.display = DisplayStyle.None;
            _popUpButton.clicked += PopUpButtonOnClicked;
            _overlay.pickingMode = PickingMode.Ignore;
            _overlay.RegisterCallback<ClickEvent>(evt => PopUpButtonOnClicked());
        }

        public void ShowPopUp(string title, string message){
            _popUpTitle.text = title;
            _popUpMessage.text = message;
            _popUp.style.display = DisplayStyle.Flex;
            _overlay.pickingMode = PickingMode.Position;
        }

        public VisualElement GetRoot(){
            return _root;
        }

        public void Show(){
            throw new System.NotImplementedException();
        }

        public void Hide(){
            _popUp.style.display = DisplayStyle.None;
            _overlay.pickingMode = PickingMode.Ignore;
        }

        void PopUpButtonOnClicked(){
            Hide();
        }
    }
}