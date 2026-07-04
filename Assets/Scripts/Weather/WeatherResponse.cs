using System;
using Core.Network;
using UnityEngine;

namespace DefaultNamespace.Weather{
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