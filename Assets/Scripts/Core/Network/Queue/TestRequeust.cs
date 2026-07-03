using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Network.Queue{
    public class TestRequest : IRequest<string>{
        public async UniTask<string> Execute(CancellationToken token){
            Debug.Log("Start");
            await UniTask.Delay(3000, cancellationToken: token);
            Debug.Log("Finish");
            return "ok";
        }
    }
}