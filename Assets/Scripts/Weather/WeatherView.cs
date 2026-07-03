using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using Zenject;

namespace DefaultNamespace.Weather{
    public class WeatherView : MonoBehaviour, IWeatherView{
        public TextMeshPro wether;
        public TextMeshPro ddd;
        [FormerlySerializedAs("Sprite")] public SpriteRenderer SpriteIMG;
        WeatherPresenter _weatherPresenter;
        CancellationTokenSource _cts;

        public void Awake(){
            _weatherPresenter.Initialize(this);
        }

        [Inject]
        public void Construct(WeatherPresenter presenter)
        {
            _weatherPresenter = presenter;
        }

        public void ShowLoading(bool value){
            throw new System.NotImplementedException();
        }

        public void SetWeather(WeatherPeriod period){
            wether.text = period.temperature.ToString();
            ddd.text = period.temperatureUnit.ToString();
            LoadSprite(period.icon,_cts.Token).Forget();
        }
        
        public async UniTask<Sprite> LoadSprite(string url, CancellationToken token)
        {
            using var request = UnityWebRequestTexture.GetTexture(url);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception(request.error);

            var texture = DownloadHandlerTexture.GetContent(request);

            var s =  Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));

            SpriteIMG.sprite = s;
            return s;
        }

        public void ShowError(string message){
            throw new System.NotImplementedException();
        }

        void OnEnable(){
            _cts = new CancellationTokenSource();
            _weatherPresenter.Refresh(_cts.Token).Forget();
        }

        void OnDisable(){
            _cts.Cancel();
            _cts.Dispose();
        }
    }
}