using System.Threading;
using Core.Network;
using Core.Network.Queue;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Weather;
using UnityEngine;

namespace DefaultNamespace.Core.Services{
    public class WeatherService : IWhetherService{
        const string url = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";
        private readonly IRequestQueue _queue;

        public WeatherService(IRequestQueue queue){
            _queue = queue;
        }

        public async UniTask<WeatherResponse> GetWeather(CancellationToken token){
            return await _queue.Enqueue<WeatherResponse>(url, token);
        }
    }
}