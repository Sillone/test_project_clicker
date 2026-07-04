using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    internal class QueuedRequest : IQueuedRequest{
        public string URL { get;}
        public  UniTaskCompletionSource<AResponse> Source { get; }
        public  CancellationToken Token { get; }
        public Func<string, AResponse> Parse { get; }
        public QueuedRequest(string url, UniTaskCompletionSource<AResponse> source, CancellationToken token, Func<string, AResponse> parse){
            URL = url;
            Source = source;
            Token = token;
            Parse = parse;
        }
    }
}