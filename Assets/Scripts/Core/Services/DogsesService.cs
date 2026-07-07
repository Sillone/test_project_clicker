using System.Threading;
using Core.Data;
using Core.Network.Responses;
using Core.Shared;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Core.Services{
    public class DogsService: IDogsService{
        readonly IRequestQueue _requestQueue;
        NetworkConfig _networkConfig;

        public DogsService(IRequestQueue requestQueue, [Inject(Id = ("NetworkConfig"))] NetworkConfig networkConfig){
            _requestQueue = requestQueue;
            _networkConfig = networkConfig;
        }
        
        public async UniTask<BreedResponse> GetBreeds(CancellationToken token){
            return await _requestQueue.Enqueue<BreedResponse>(_networkConfig.BreedUrl, token);
        }

        public async UniTask<BreedDescriptionResponse> GetBreedDescriptionById(string id, CancellationToken token){
            return await _requestQueue.Enqueue<BreedDescriptionResponse>(_networkConfig.BreedDescriptionUrl + id, token);
        }
    }
}