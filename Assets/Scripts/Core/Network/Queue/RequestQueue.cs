using System;
using System.Collections.Concurrent;
using System.Threading;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

namespace Core.Network.Queue{
    public class RequestQueue : IRequestQueue{
        readonly ConcurrentQueue<IRequest> _queue = new();
        [Inject] IHttpService _httpService;
        bool _isProcessing;

        public async UniTask<T> Enqueue<T>(string url, CancellationToken token) where T : AResponse{
            var source = new UniTaskCompletionSource<AResponse>();
            var queuedRequest = new Request(url, source, token, r => JsonUtility.FromJson<T>(r));

            _queue.Enqueue(queuedRequest);

            if (!_isProcessing) {
                _isProcessing = true;
                ProcessQueue().Forget();
            }

            var result = await source.Task;
            return result as T;
        }

        async UniTask ProcessQueue(){
            while (_queue.Count > 0) {
                _queue.TryDequeue(out var request);
                await Execute(request);
            }

            _isProcessing = false;
        }

        async UniTask Execute(IRequest request){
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