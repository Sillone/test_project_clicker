using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Weather;

namespace DefaultNamespace.Core.Services{
    public interface IWhetherService{
        UniTask<WeatherResponse> GetWeather(CancellationToken token);
    }
}