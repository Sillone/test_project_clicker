using System;
using Core.Shared;

namespace Core.Network.Responses{
    [Serializable]
    public class WeatherResponse : AResponse{
        public WeatherProperties properties;
    }

    [Serializable]
    public class WeatherProperties{
        public WeatherPeriod[] periods;
    }

    [Serializable]
    public class WeatherPeriod{
        public string name;
        public int temperature;
        public string temperatureUnit;
        public string icon;
    }
}