using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Core.Network{
    public class HttpService : IHttpService{
        public async UniTask<string> Get(string url, CancellationToken cancellationToken){
            using var request = UnityWebRequest.Get(url);
            await request.SendWebRequest().WithCancellation(cancellationToken);

            if (request.result != UnityWebRequest.Result.Success) {
                throw new UnityWebRequestException(request);
            }

            return request.downloadHandler.text;
        }
    }
}