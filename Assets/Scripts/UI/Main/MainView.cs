using Core.Shared;
using UI.Clicker;
using UI.Dogs;
using UI.Overlay;
using UI.Weather;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Zenject;

namespace UI.Main{
    public class MainView{
        [Inject] UIDocument UIDocument;
        [Inject] IOverlayView _overlayView;
        [Inject] IWeatherView _weatherView;
        [Inject] IClickerView _clickerView;
        [Inject] IDogsView _dogsView;

        VisualElement _root;
        Button _clickerBtn;
        Button _weatherBtn;
        Button _dogsBtn;

        public UnityAction<TabType> OnTabSelected;
        public UnityAction<Vector2> OnAspectChanged;

        MainView(UIDocument uiDocument){
            UIDocument = uiDocument;
        }

        public void Initialize(){
            _root = UIDocument.rootVisualElement;
            _weatherBtn = _root.Q<Button>("Weather");
            _dogsBtn = _root.Q<Button>("Dogs");
            _clickerBtn = _root.Q<Button>("Clicker");

            _weatherBtn.clicked += () => OnTabSelected?.Invoke(TabType.Weather);
            _dogsBtn.clicked += () => OnTabSelected?.Invoke(TabType.Dogs);
            _clickerBtn.clicked += () => OnTabSelected?.Invoke(TabType.Clicker);

            _root.Add(_overlayView.GetRoot());
            _root.Q<VisualElement>("Content").Add(_clickerView.GetRoot());
            _root.Q<VisualElement>("Content").Add(_weatherView.GetRoot());
            _root.Q<VisualElement>("Content").Add(_dogsView.GetRoot());

            _root.RegisterCallback<GeometryChangedEvent>(e => OnAspectChanged?.Invoke(e.newRect.size));
        }

        public Vector2 GetResolution(){
            return _root.contentRect.size;
        }
    }
}