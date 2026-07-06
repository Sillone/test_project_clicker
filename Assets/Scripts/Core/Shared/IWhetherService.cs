using System.Threading;
using Core.Network.Responses;
using Cysharp.Threading.Tasks;

namespace Core.Shared{
    public interface IWhetherService{
        UniTask<WeatherResponse> GetWeather(CancellationToken token);
        UniTask<TextureResponse> LoadTexture(string url,CancellationToken token);
    }
}