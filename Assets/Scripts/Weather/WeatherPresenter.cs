using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Core.Services;
using UnityEngine;

namespace DefaultNamespace.Weather{
    public class WeatherPresenter{
        private WeatherView _view;
        CancellationTokenSource _cts;
        readonly IWhetherService _service;
        public WeatherPresenter(IWhetherService service, WeatherView _weatherView){
            _service = service;
            _view = _weatherView;
            _cts = new CancellationTokenSource();
        }

        public async UniTask Refresh(){
            Debug.Log("WeatherPresenter :: Refresh");
            while (!_cts.Token.IsCancellationRequested) {
                var weather = await _service.GetWeather(_cts.Token);
                _view.SetWeather(weather.properties.periods[0]);

                await UniTask.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellationToken: _cts.Token);
            }
        }
    }
}