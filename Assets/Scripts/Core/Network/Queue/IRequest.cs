using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public interface IRequest<T>{
        UniTask<T> Execute(CancellationToken token);
    }
}