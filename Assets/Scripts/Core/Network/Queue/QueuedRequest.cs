using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    internal class QueuedRequest<T> : IQueuedRequest{
        readonly IRequest<T> _request;
        readonly UniTaskCompletionSource<T> _source;
        readonly CancellationToken _token;

        public QueuedRequest(IRequest<T> request, UniTaskCompletionSource<T> source, CancellationToken token){
            _request = request;
            _source = source;
            _token = token;
        }


        public async UniTask Execute(){
            if (_token.IsCancellationRequested) {
                _source.TrySetCanceled(_token);
                return;
            }

            try {
                var result = await _request.Execute(_token);
                _source.TrySetResult(result);
            }
            catch (OperationCanceledException) {
                _source.TrySetCanceled(_token);
            }
            catch (Exception e) {
                _source.TrySetException(e);
            }


        }
    }
}