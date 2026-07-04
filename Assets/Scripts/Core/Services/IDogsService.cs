using System.Threading;
using Cysharp.Threading.Tasks;

namespace DefaultNamespace.Core.Services{
    public interface IDogsService{
        UniTask<BreedResponse> GetBreeds(CancellationToken token);
    }
}