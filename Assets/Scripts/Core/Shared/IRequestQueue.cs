using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Shared{
    public interface IRequestQueue{
        UniTask<T> Enqueue<T>(string url, CancellationToken token) where T : AResponse;
    }
}