using System;
using System.Threading;
using Core.Shared;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    internal class Request : IRequest{
        public string URL { get;}
        public  UniTaskCompletionSource<AResponse> Source { get; }
        public  CancellationToken Token { get; }
        public Func<string, AResponse> Parse { get; }
        public Request(string url, UniTaskCompletionSource<AResponse> source, CancellationToken token, Func<string, AResponse> parse){
            URL = url;
            Source = source;
            Token = token;
            Parse = parse;
        }
    }
}