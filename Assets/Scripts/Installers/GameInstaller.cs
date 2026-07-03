using Core.Network;
using Core.Network.Queue;
using DefaultNamespace.Core.Services;
using DefaultNamespace.Weather;
using Zenject;

public class GameInstaller : MonoInstaller{
    
    public override void InstallBindings(){
        Container.Bind<TestService>().AsSingle();
        Container.Bind<IHttpService>().To<HttpService>().AsSingle();
        Container.Bind<IRequestQueue>().To<RequestQueue>().AsSingle();
        Container.Bind<IWhetherService>().To<WeatherService>().AsSingle();
        Container.BindInterfacesAndSelfTo<WeatherPresenter>().AsSingle();
    }
}