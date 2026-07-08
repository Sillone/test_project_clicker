using Core.Network.Responses;
using Core.Shared;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Weather{
    public class WeatherView : IWeatherView{
        public bool IsShown => _root.style.display == DisplayStyle.Flex;

        VisualElement _root;
        VisualElement _loaderHolder;
        Label _temperature;
        Label _units;
        Image _image;

        WeatherView([Inject(Id = "WeatherUI")] VisualTreeAsset weatherView){
            _root = weatherView.InstantiateFullSize();
            _root.style.display = DisplayStyle.None;

            _loaderHolder = _root.Q<VisualElement>("WeatherView");
            _temperature = _root.Q<Label>("Temperature");
            _units = _root.Q<Label>("Units");
            _image = _root.Q<Image>("Image");
        }

        public async void SetWeather(WeatherPeriod period, Texture image){
            _temperature.text = period.temperature.ToString();
            _units.text = period.temperatureUnit;
            _image.image = image;
        }

        public VisualElement GetLoaderHolder(){
            return _loaderHolder;
        }

        public VisualElement GetRoot(){
            return _root;
        }

        public void Show(){
            _root.style.display = DisplayStyle.Flex;
        }

        public void Hide(){
            _root.style.display = DisplayStyle.None;
        }
    }
}