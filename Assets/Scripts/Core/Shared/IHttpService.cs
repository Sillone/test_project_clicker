using System.Threading;
using Core.Network.Responses;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Shared{
    public interface IHttpService{
        UniTask<string> Get(string url, CancellationToken cancellationToken);
        UniTask<TextureResponse> GetTexture(string url, CancellationToken cancellationToken);

    }
}