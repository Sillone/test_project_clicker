using System.Threading;
using Core.Network;
using Core.Network.Queue;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Weather;
using UnityEngine;
using Zenject;

namespace DefaultNamespace{
    public class TestNetwork : MonoBehaviour{
        [Inject] private IHttpService _httpService;
        [Inject] private IRequestQueue _requestQueue;
        CancellationTokenSource _cts = new CancellationTokenSource();
        private void Start(){
            Debug.Log(_httpService != null);
            Debug.Log(_requestQueue != null);
            Test().Forget();
        }
        
        
        private async UniTask Test(){
            var ctc = new CancellationToken();
            var request = new HttpRequest<WeatherResponse>(
                _httpService,
                "https://api.weather.gov/gridpoints/TOP/32,81/forecast",
                json => JsonUtility.FromJson<WeatherResponse>(json));

            var response = await _requestQueue.Enqueue(request, ctc);

            Debug.Log(response.properties.periods[0].name);
            Debug.Log(response.properties.periods[0].temperature);
            Debug.Log(response.properties.periods[0].icon);
        }
    }
}