using System.Threading;
using Core.Network.Responses;
using Cysharp.Threading.Tasks;

namespace Core.Shared{
    public interface IDogsService{
        UniTask<BreedResponse> GetBreeds(CancellationToken token);
        UniTask<BreedDescriptionResponse> GetBreedDescriptionById(string id,CancellationToken token);
    }
}