using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public interface IQueuedRequest{
        public string URL { get;}
        public  UniTaskCompletionSource<AResponse> Source { get; }
        
        public CancellationToken Token { get; }
        public Func<string, AResponse> Parse { get; }
    }
}