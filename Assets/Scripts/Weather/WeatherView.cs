using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using Zenject;

namespace DefaultNamespace.Weather{
    public class WeatherView : IWeatherView{
        public VisualElement Root { get; }
        WeatherPresenter _weatherPresenter;
        CancellationTokenSource _cts;

        Label _temperature;
        Label _units;
        Image _image;

        WeatherView( [Inject(Id = "WeatherView")] VisualTreeAsset weatherView){
            Root = weatherView.Instantiate();
            _cts = new CancellationTokenSource();

            _temperature = Root.Q<Label>("Temperature");
            _units = Root.Q<Label>("Units");
            _image = Root.Q<Image>("Image");
        }
       

        public void ShowLoading(bool value){
            throw new System.NotImplementedException();
        }

        public async void SetWeather(WeatherPeriod period){
            _temperature.text = period.temperature.ToString();
            _units.text = period.temperatureUnit;
            _image.image = await LoadTexture(period.icon, _cts.Token);

        }
        
        public async UniTask<Texture> LoadTexture(string url, CancellationToken token)
        {
            using var request = UnityWebRequestTexture.GetTexture(url);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception(request.error);

            var texture = DownloadHandlerTexture.GetContent(request);

            return texture;
        }

        public void ShowError(string message){
            throw new System.NotImplementedException();
        }

        void OnDisable(){
            _cts.Cancel();
            _cts.Dispose();
        }
    }
}