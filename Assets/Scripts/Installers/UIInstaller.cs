using UI.Clicker;
using UI.Dogs;
using UI.Loader;
using UI.Main;
using UI.Overlay;
using UI.Weather;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace Installers{
    public class UIInstaller : MonoInstaller{
        [SerializeField] UIDocument _UIDocument;

        [SerializeField] VisualTreeAsset _clickerUI;
        [SerializeField] VisualTreeAsset _weatherUI;
        [SerializeField] VisualTreeAsset _dogsUI;
        [SerializeField] VisualTreeAsset _dogsRowUI;
        [SerializeField] VisualTreeAsset _overlayUI;
        
        [SerializeField] VisualTreeAsset _loaderUI;

        public override void InstallBindings(){
            Container.BindInstance(_UIDocument);

            Container.BindInstance(_weatherUI).WithId("WeatherUI");
            Container.BindInstance(_dogsUI).WithId("DogsUI");
            Container.BindInstance(_dogsRowUI).WithId("DogsRowUI");
            Container.BindInstance(_overlayUI).WithId("OverlayUI");
            Container.BindInstance(_clickerUI).WithId("ClickerUI");
            Container.BindInstance(_loaderUI).WithId("LoaderUI");

            Container.BindInterfacesAndSelfTo<MainView>().AsSingle();
            Container.BindInterfacesAndSelfTo<OverlayView>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherView>().AsSingle();
            Container.BindInterfacesAndSelfTo<DogsView>().AsSingle();
            Container.BindInterfacesAndSelfTo<ClickerView>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<OverlayPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<DogPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<ClickerPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<MainPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoaderProvider>().AsSingle();
            
        }
    }
}