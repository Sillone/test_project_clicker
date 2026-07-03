using System.Threading;
using Core.Network.Queue;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DefaultNamespace{
    public class TestRequest : IRequest<string>
    {
        private readonly int _id;

        public TestRequest(int id)
        {
            _id = id;
        }

        public async UniTask<string> Execute(CancellationToken token)
        {
            Debug.Log($"Start {_id}");

            await UniTask.Delay(2000, cancellationToken: token);

            Debug.Log($"Finish {_id}");

            return _id.ToString();
        }
    }
}