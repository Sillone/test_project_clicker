using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Shared{
    public interface IHttpService{
        UniTask<string> Get(string url, CancellationToken cancellationToken);
    }
}