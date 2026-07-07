using Core.Data;
using Core.Services;
using Core.Shared;
using Zenject;

namespace Core.Workers{
    public class EnergyRegenWorkers: ARepeatingTimer, IInitializable{
        ClickerConfig _config;
        ClickerEconomyService _economyService;

        public EnergyRegenWorkers([Inject(Id = "Config")]ClickerConfig config, ClickerEconomyService economyService){
            _config = config;
            _economyService = economyService;

            _onTick += () => _economyService.RegenEnergy();
           
        }

        public void Initialize(){
            RunLoop(_config.EnergyRegenInterval, _cts.Token);
        }
    }
}