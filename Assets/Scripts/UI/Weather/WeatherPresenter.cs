using System;
using System.Threading;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UI.Loader;

namespace UI.Weather{
    public class WeatherPresenter : ITabPresenter{
        CancellationTokenSource _cts;

        readonly IWeatherView _view;
        readonly IWhetherService _service;
        readonly ILoaderProvider _loaderProvider;

        public WeatherPresenter(IWhetherService service, WeatherView weatherView, ILoaderProvider loaderProvider){
            _service = service;
            _view = weatherView;
            _loaderProvider = loaderProvider;

            _view.Hide();
        }

        public void Show(){
            if (_view.IsShown) {
                return;
            }

            _view.Show();

            _cts = new CancellationTokenSource();
            Refresh(_cts.Token).Forget();
        }

        public void Hide(){
            if (!_view.IsShown) {
                return;
            }

            StopCurrentLoop();
            _view.Hide();

        }

        async UniTask Refresh(CancellationToken token){
            while (!token.IsCancellationRequested) {
                var loader = _loaderProvider.Get(LoaderId.Tab);
                loader.AttachTo(_view.GetLoaderHolder());

                try {
                    var weatherResponse = await _service.GetWeather(token);
                    var textureResponse =
                        await _service.LoadTexture(weatherResponse.properties.periods[0].icon, token);

                    _view.SetWeather(weatherResponse.properties.periods[0], textureResponse.Image);
                    _view.Show();
                    loader.Detach();

                    await UniTask.Delay(TimeSpan.FromSeconds(5), cancellationToken: token);
                }
                catch (OperationCanceledException) {
                    loader.Detach();
                    return;
                }
                catch (Exception e) {
                    Console.WriteLine(e);
                    loader.Detach();
                }
            }
        }

        void StopCurrentLoop(){
            if (_cts == null) return;

            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}