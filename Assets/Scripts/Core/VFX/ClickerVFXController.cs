using System;
using Core.Shared;
using UI.Clicker;
using Zenject;

namespace Core.VFX{
    public class ClickerVFXController : IInitializable, IDisposable{
    IClickerEconomyService _economyService;
    VfxCoordinateConverter _converter;
    private readonly ParticleBurstView.Factory _particleFactory;
    ClickerPresenter _clickerPresenter;

    public ClickerVFXController(IClickerEconomyService economyService, ClickerPresenter clickerPresenter,
        VfxCoordinateConverter converter, ParticleBurstView.Factory particleFactory){
        _economyService = economyService;
        _clickerPresenter = clickerPresenter;
        _converter = converter;
        _particleFactory = particleFactory;

    }

    void OnCollect(){
        var brust = _particleFactory.Create();
        var position = _clickerPresenter.GetTapButton();
        var worldpos = _converter.ToWorldPoint(position.Key,position.Value);
        brust.Play(worldpos);
    }

    public void Initialize(){
        _economyService.OnCollect += OnCollect;
    }

    public void Dispose(){
        _economyService.OnCollect -= OnCollect;
    }
    }
}