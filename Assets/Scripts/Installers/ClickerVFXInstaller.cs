using Core.Controllers;
using Core.VFX;
using UnityEngine;
using Zenject;

namespace Installers{
    public class ClickerVFXInstaller : MonoInstaller{
        [SerializeField] Camera _VFXCamera;
        [SerializeField] ParticleBurstView _particleBurstPrefab;

        public override void InstallBindings(){
            Container.Bind<VfxCoordinateConverter>()
                .FromMethod(_ => new VfxCoordinateConverter(_VFXCamera, 10f)).AsSingle();

            Container.BindFactory<ParticleBurstView, ParticleBurstView.Factory>()
                .FromPoolableMemoryPool<ParticleBurstView, ParticleBurstView.Pool>(poolBinder => poolBinder
                    .WithInitialSize(3)
                    .FromComponentInNewPrefab(_particleBurstPrefab)
                    .UnderTransformGroup("ParticleBursts"));
            
            Container.BindInterfacesAndSelfTo<ClickerVFXController>()
                .AsSingle()
                .NonLazy();

            Container.BindInterfacesAndSelfTo<VFXRenderTextureController>().AsSingle().WithArguments(_VFXCamera);
        }
    }
}