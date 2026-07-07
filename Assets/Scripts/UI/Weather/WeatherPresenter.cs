using System;
using System.Threading;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UI.Loader;
using UnityEngine.UIElements;
using Zenject;

namespace UI.Weather{
    public class WeatherPresenter : ITabPresenter{
        WeatherView _view;
        CancellationTokenSource _cts;
        readonly IWhetherService _service;
        [Inject] readonly ILoaderProvider _loaderProvider;

        public WeatherPresenter(IWhetherService service, WeatherView _weatherView){
            _service = service;
            _view = _weatherView;

            _view.SetDisplayed(false);
        }

        private async UniTask Refresh(CancellationToken token){
            while (!token.IsCancellationRequested) {
                var loader = _loaderProvider.Get(LoaderId.Tab);
                loader.AttachTo(_view.Root.Q<VisualElement>("WeatherView"));

                try {
                    var weatherResponse = await _service.GetWeather(token);
                    var textureResponse =
                        await _service.LoadTexture(weatherResponse.properties.periods[0].icon, token);

                    _view.SetWeather(weatherResponse.properties.periods[0], textureResponse.Image);
                    _view.SetDisplayed(true);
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

        public void Show(){
            _view.Root.style.display = DisplayStyle.Flex;
            _view.Root.style.display = DisplayStyle.Flex;

            _cts = new CancellationTokenSource();
            Refresh(_cts.Token).Forget();
        }

        public void Hide(){
            if (_view.Root.style.display == DisplayStyle.None) {
                return;
            }

            _cts.Cancel();
            _view.Root.style.display = DisplayStyle.None;
        }

        private void StopCurrentLoop(){
            if (_cts == null) return;

            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}