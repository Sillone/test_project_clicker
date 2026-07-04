using System.Threading;
using Core.Network.Queue;
using Cysharp.Threading.Tasks;
using Zenject;

namespace DefaultNamespace.Core.Services{
    public class DogsesService: IDogsService{
        static string url = "https://dogapi.dog/api/v2/breeds?page%5Bnumber%5D=1&page%5Bsize%5D=10";
        private readonly IRequestQueue _requestQueue;

        public DogsesService(IRequestQueue requestQueue){
            _requestQueue = requestQueue;
        }
        
        public async UniTask<BreedResponse> GetBreeds(CancellationToken token){
            return await _requestQueue.Enqueue<BreedResponse>(url, token);
        }
    }
}