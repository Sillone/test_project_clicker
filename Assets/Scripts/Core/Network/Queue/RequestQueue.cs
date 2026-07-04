using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Core.Network.Queue{
    public class RequestQueue : IRequestQueue {
        private readonly System.Collections.Generic.Queue<IQueuedRequest> _queue = new();
        bool _isProcessing;
        object _locker; // Locker for race condition;
        [Inject] 
        IHttpService _httpService;

        public async UniTask<T> Enqueue<T> (string url, CancellationToken token) where T : AResponse {
            var source = new UniTaskCompletionSource<AResponse>();
            var queuedRequest = new QueuedRequest(url, source, token,r => JsonUtility.FromJson<T>(r));

            _queue.Enqueue(queuedRequest);

            if (!_isProcessing) {
                _isProcessing = true;
                ProcessQueue().Forget();
            }
            var result = await source.Task;
            return result as T;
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
                await Execute(request);
            }
        }
        
        
        private async UniTask Execute(IQueuedRequest request){
            if (request.Token.IsCancellationRequested) {
                request.Source.TrySetCanceled(request.Token);
                return;
            }

            try {
                var json = await _httpService.Get(request.URL, request.Token);
                request.Source.TrySetResult(request.Parse(json));
            }
            catch (OperationCanceledException) {
                request.Source.TrySetCanceled(request.Token);
            }
            catch (Exception e) {
                request.Source.TrySetException(e);
            }
        }
        
        
    }
}