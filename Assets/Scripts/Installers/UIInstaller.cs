using DefaultNamespace.Dogs;
using DefaultNamespace.UI;
using DefaultNamespace.Weather;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace DefaultNamespace.Installers{
    public class UIInstaller : MonoInstaller{
        [SerializeField] UIDocument _mainView;

        [SerializeField] VisualTreeAsset _clickerView;
        [SerializeField] VisualTreeAsset _weatherView;
        [SerializeField] VisualTreeAsset _dogsView;
        [SerializeField] VisualTreeAsset _dogsLine;

        public override void InstallBindings(){
            Container.BindInstance(_mainView);
            Container.BindInstance(_clickerView);
            Container.BindInstance(_weatherView).WithId("WeatherView");
            
            Container.BindInstance(_dogsView).WithId("DogsView");
            Container.BindInstance(_dogsLine).WithId("DogsLine");

            Container.Bind<MainView>().AsSingle();
            Container.Bind<WeatherView>().AsSingle();
            Container.Bind<DogsView>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<WeatherPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<DogPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<MainPresenter>().AsSingle();
        }
    }
}