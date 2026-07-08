using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Core.VFX{
    public sealed class ParticleBurstView : MonoBehaviour, IPoolable<IMemoryPool>{
        [SerializeField] private ParticleSystem _particleSystem;

        private IMemoryPool _pool;

        public void Play(Vector3 worldPosition){
            transform.position = worldPosition;
            _particleSystem.Clear(true);
            _particleSystem.Play(true);
            WaitForFinishAsync().Forget();
        }

        private async UniTaskVoid WaitForFinishAsync(){
            await UniTask.WaitUntil(() => !_particleSystem.IsAlive(true));
            _pool?.Despawn(this);
        }

        void IPoolable<IMemoryPool>.OnSpawned(IMemoryPool pool){
            _pool = pool;
            gameObject.SetActive(true);
        }

        void IPoolable<IMemoryPool>.OnDespawned(){
            gameObject.SetActive(false);
            _pool = null;
        }

        public void OnSpawned(){
            throw new System.NotImplementedException();
        }

        public sealed class Factory : PlaceholderFactory<ParticleBurstView>{
        }

        public sealed class Pool : PoolableMemoryPool<IMemoryPool,ParticleBurstView>{
        }
    }
}