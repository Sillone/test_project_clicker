using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Network.Queue{
    public class HttpRequest<T> : IRequest<T>{
        private readonly IHttpService _httpService;
        private readonly string _url;
        private readonly Func<string, T> _parser;

        public HttpRequest(IHttpService httpService, string url, Func<string, T> parser){
            _httpService = httpService;
            _url = url;
            _parser = parser;
        }

        public async UniTask<T> Execute(CancellationToken token){
            var json = await _httpService.Get(_url, token);
            return _parser(json);
        }
    }
}