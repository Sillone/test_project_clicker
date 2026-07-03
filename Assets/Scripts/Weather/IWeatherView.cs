using UnityEngine;

namespace DefaultNamespace.Weather{
    public interface IWeatherView{
        void ShowLoading(bool value);
        void SetWeather(WeatherPeriod period);
        void ShowError(string message);
    }
}