using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Events;

namespace Core.Shared{
    public abstract class ARepeatingTimer : IDisposable{
        protected UnityAction _onTick;
        protected CancellationTokenSource _cts = new();

        protected async UniTask RunLoop(float intervalSeconds, CancellationToken token){
            while (!token.IsCancellationRequested) {
                await UniTask.Delay(TimeSpan.FromSeconds(intervalSeconds), cancellationToken: token)
                    .SuppressCancellationThrow();
                
                if (token.IsCancellationRequested) return;
 
                _onTick.Invoke();
            }
        }

        public void Dispose(){
            if (_cts != null) {
                _cts.Cancel();
                _cts.Dispose();
            }
        }
    }
}