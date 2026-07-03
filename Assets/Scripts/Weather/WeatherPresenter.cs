using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Core.Services;

namespace DefaultNamespace.Weather{
    public class WeatherPresenter{
        private IWeatherView _view;
        readonly IWhetherService _service;

        public void Initialize(IWeatherView view){
            _view = view;
        }
        public WeatherPresenter(IWhetherService service){
            _service = service;
        }

        public async UniTask Refresh(CancellationToken token){
            while (!token.IsCancellationRequested) {
                var weather = await _service.GetWeather(token);
                _view.SetWeather(weather.properties.periods[0]);

                await UniTask.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellationToken: token);
            }
        }
    }
}