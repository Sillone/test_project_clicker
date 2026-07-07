using Core.Data;
using Core.Services;
using Core.Shared;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Core.Workers{
    public class AutoCollectWorker :  ARepeatingTimer, IInitializable{
        ClickerConfig _config;
        ClickerEconomyService _economyService;
        public AutoCollectWorker([Inject(Id = "Config")]ClickerConfig config, ClickerEconomyService economyService){
            _config = config;
            _economyService = economyService;

            _onTick += () => _economyService.Collect();
        }

        public void Initialize(){
            RunLoop(_config.AutoCollectInterval, _cts.Token).Forget();
        }
    }
}