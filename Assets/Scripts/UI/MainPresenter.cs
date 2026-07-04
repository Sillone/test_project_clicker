using System;
using DefaultNamespace.Dogs;
using DefaultNamespace.Weather;
using Zenject;

namespace DefaultNamespace.UI{
    public class MainPresenter : IInitializable{
        [Inject]MainView _mainView;
        [Inject]WeatherPresenter _weatherPresenter;
        [Inject]DogPresenter _dogPresenter;

        void OnTabSelected(TabType type){
            switch (type) {
                case TabType.Clicker:
                    break;
                case TabType.Weather:
                    _weatherPresenter.Refresh();
                    break;
                case TabType.Dogs:
                    _dogPresenter.GetBreeds();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public void Initialize(){
            _mainView.Initialize();
            _mainView.OnTabSelected += OnTabSelected;
            OnTabSelected(TabType.Clicker);
        }
    }
}