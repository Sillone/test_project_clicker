using Core.Network;
using Core.Network.Queue;
using DefaultNamespace.Core.Services;
using DefaultNamespace.UI;
using DefaultNamespace.Weather;
using Zenject;

public class GameInstaller : MonoInstaller{
    public override void InstallBindings(){
        Container.Bind<IHttpService>().To<HttpService>().AsSingle();
        Container.Bind<IRequestQueue>().To<RequestQueue>().AsSingle();
        Container.Bind<IWhetherService>().To<WeatherService>().AsSingle();
        Container.Bind<IDogsService>().To<DogsesService>().AsSingle();

    }
}