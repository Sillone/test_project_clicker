using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public interface IRequestQueue{
        UniTask<T> Enqueue<T>(IRequest<T> request, CancellationToken token);
    }
}