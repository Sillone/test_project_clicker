using Core.Data;
using Core.Model;
using Core.Network;
using Core.Network.Queue;
using Core.Services;
using Core.Shared;
using Core.Workers;
using UnityEngine;
using Zenject;

namespace Installers{
    public class GameInstaller : MonoInstaller{

        [SerializeField] ClickerConfig _config;
        [SerializeField] NetworkConfig _networkConfig;

        public override void InstallBindings(){
            Container.BindInstance(_config).WithId("Config").AsSingle();
            Container.BindInstance(_networkConfig).WithId("NetworkConfig").AsSingle();

            Container.BindInterfacesAndSelfTo<RequestQueue>().AsSingle();
            Container.BindInterfacesAndSelfTo<HttpService>().AsSingle();
            Container.BindInterfacesAndSelfTo<OverlayService>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherService>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherService>().AsSingle();
            Container.BindInterfacesAndSelfTo<ClickerEconomyService>().AsSingle();

            Container.BindInterfacesAndSelfTo<CurrencyModel>().AsSingle();
            Container.BindInterfacesAndSelfTo<EnergyModel>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<AutoCollectWorker>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<EnergyRegenWorkers>().AsSingle().NonLazy();
        }
    }
}
