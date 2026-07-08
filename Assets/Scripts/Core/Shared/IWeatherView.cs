using Core.Network.Responses;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Shared{
    public interface IWeatherView : ITabView{
        void SetWeather(WeatherPeriod period, Texture image);
        VisualElement GetLoaderHolder();
    }
}