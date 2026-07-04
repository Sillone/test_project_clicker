using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public interface IRequestQueue{
        UniTask<T> Enqueue<T>(string url, CancellationToken token) where T : AResponse;
    }
}