using System.Threading;
using Core.Network;
using Core.Network.Queue;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Weather;
using UnityEngine;

namespace DefaultNamespace.Core.Services{
    public class WeatherService : IWhetherService{
        private readonly IRequestQueue _queue;
        private readonly IHttpService _http;

        public WeatherService(IRequestQueue queue, IHttpService http){
            _queue = queue;
            _http = http;
        }

        public async UniTask<WeatherResponse> GetWeather(CancellationToken token){
            var request = new HttpRequest<WeatherResponse>(
                _http,
                "https://api.weather.gov/gridpoints/TOP/32,81/forecast",
                Parse);

            return await _queue.Enqueue(request, token);
        }

        private WeatherResponse Parse(string json){
            return JsonUtility.FromJson<WeatherResponse>(json);
        }
    }
}