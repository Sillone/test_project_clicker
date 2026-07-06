using Core.Network.Responses;
using Core.Shared;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Weather{
    public class WeatherView : IWeatherView{
        public VisualElement Root { get; }
        WeatherPresenter _weatherPresenter;

        Label _temperature;
        Label _units;
        Image _image;

        WeatherView([Inject(Id = "WeatherUI")] VisualTreeAsset weatherView){
            Root = weatherView.InstantiateFullSize();
            Root.style.display = DisplayStyle.None;
            _temperature = Root.Q<Label>("Temperature");
            _units = Root.Q<Label>("Units");
            _image = Root.Q<Image>("Image");
        }

        public void SetDisplayed(bool value){
            Root.Q<VisualElement>("WeatherContent").style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public async void SetWeather(WeatherPeriod period, Texture image){
            _temperature.text = period.temperature.ToString();
            _units.text = period.temperatureUnit;
            _image.image = image;

        }
        
        public void Show(){
            Root.style.display =  DisplayStyle.Flex;
        }

        public void Hide(){
            Root.style.display =  DisplayStyle.None;
        }
    }
}