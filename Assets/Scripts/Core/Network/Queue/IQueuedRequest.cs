using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    internal interface IQueuedRequest{
        UniTask Execute();
    }
}