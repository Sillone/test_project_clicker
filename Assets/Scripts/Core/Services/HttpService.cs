using System;
using System.Threading;
using Core.Network.Responses;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Core.Services{
    public class HttpService : IHttpService{
        public async UniTask<string> Get(string url, CancellationToken cancellationToken){
            using var request = UnityWebRequest.Get(url);
            await request.SendWebRequest().WithCancellation(cancellationToken);

            if (request.result != UnityWebRequest.Result.Success) {
                throw new UnityWebRequestException(request);
            }

            return request.downloadHandler.text;
        }
        
        public async UniTask<TextureResponse> GetTexture(string url, CancellationToken cancellationToken){
            using var request = UnityWebRequestTexture.GetTexture(url);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception(request.error);

            var texture = DownloadHandlerTexture.GetContent(request);
            return new TextureResponse() { Image = texture };
        }
    }
}