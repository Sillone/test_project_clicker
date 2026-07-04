using System;
using DefaultNamespace.Dogs;
using DefaultNamespace.Weather;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Zenject;

namespace DefaultNamespace.UI{
    public class MainView {
        [Inject]UIDocument UIDocument;
        VisualElement _root;

        [Inject] WeatherView _weatherView;
        [Inject] DogsView _dogsView;
        
        
        Button _clickerBtn;
        Button _weatherBtn;
        Button _dogsBtn;
        
        public UnityAction<TabType> OnTabSelected;

        MainView(UIDocument uiDocument){
            UIDocument = uiDocument;
        }

        public void Initialize(){
            _root = UIDocument.rootVisualElement;
            _weatherBtn = _root.Q<Button>("Weather");
            _dogsBtn = _root.Q<Button>("Dogs");

            _weatherBtn.clicked += () => OnTabSelected?.Invoke(TabType.Weather);
            _dogsBtn.clicked += () =>  OnTabSelected?.Invoke(TabType.Dogs);
            _root.Q<VisualElement>("Content").Add(_weatherView.Root);
            _root.Q<VisualElement>("Content").Add(_dogsView.Root);
        }
    }
}