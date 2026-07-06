using System;
using System.Threading;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UI.Loader;
using UnityEngine.UIElements;
using Zenject;

namespace UI.Weather{
    public class WeatherPresenter: ITabPresenter{
        WeatherView _view;
        CancellationTokenSource _cts;
        readonly IWhetherService _service;
        [Inject]readonly ILoaderProvider _loaderProvider;
        public WeatherPresenter(IWhetherService service, WeatherView _weatherView){
            _service = service;
            _view = _weatherView;
            
            _view.SetDisplayed(false);
        }

        public async UniTask Refresh(){
            while (!_cts.Token.IsCancellationRequested) {
                var loader = _loaderProvider.Get(LoaderId.Tab);
                loader.AttachTo(_view.Root.Q<VisualElement>("WeatherView"));

                var weatherResponse = await _service.GetWeather(_cts.Token);
                var textureResponse = await _service.LoadTexture(weatherResponse.properties.periods[0].icon, _cts.Token);
                _view.SetWeather(weatherResponse.properties.periods[0],textureResponse.Image);
                _view.SetDisplayed(true);

                loader.Detach();
                await UniTask.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellationToken: _cts.Token);
            }
        }

        public void Show(){
            _view.Root.style.display =  DisplayStyle.Flex;
            _cts = new CancellationTokenSource();
            Refresh().Forget();
        }

        public void Hide(){
            if (_cts != null) {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
            _view.Root.style.display =  DisplayStyle.None;
        }
    }
}