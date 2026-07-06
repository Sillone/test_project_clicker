using System.Threading;
using Core.Data;
using Core.Network.Responses;
using Core.Shared;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Core.Services{
    public class WeatherService : IWhetherService{
        readonly IRequestQueue _queue;
        NetworkConfig _networkConfig;

        public WeatherService(IRequestQueue queue, [Inject(Id = ("NetworkConfig"))] NetworkConfig networkConfig){
            _networkConfig = networkConfig;
            _queue = queue;
        }

        public async UniTask<WeatherResponse> GetWeather(CancellationToken token){
            return await _queue.Enqueue<WeatherResponse>(_networkConfig.WeatherUrl, token);
        }

        public async UniTask<TextureResponse> LoadTexture(string url, CancellationToken token){
            return await _queue.Enqueue<TextureResponse>(url, token);
        }
    }
}