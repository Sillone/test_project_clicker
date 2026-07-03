using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public class RequestQueue : IRequestQueue{
        private readonly System.Collections.Generic.Queue<IQueuedRequest> _queue = new();
        bool _isProcessing;

        public UniTask<T> Enqueue<T>(IRequest<T> request, CancellationToken token){
            var source = new UniTaskCompletionSource<T>();
            var queuedRequest = new QueuedRequest<T>(request, source, token);

            _queue.Enqueue(queuedRequest);

            if (!_isProcessing) {
                _isProcessing = true;
                ProcessQueue().Forget();
            }

            return source.Task;
        }

        async UniTask ProcessQueue(){
            while (true) {
                if (_queue.Count == 0) {
                    _isProcessing = false;

                    if (_queue.Count == 0) {
                        break;
                    }

                    _isProcessing = true;
                }

                var request = _queue.Dequeue();
                await request.Execute();
            }
        }
    }
}