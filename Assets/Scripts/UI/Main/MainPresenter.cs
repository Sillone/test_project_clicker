using System;
using Core.Shared;
using UI.Clicker;
using UI.Dogs;
using UI.Weather;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace UI.Main{
    public class MainPresenter : IInitializable, IDisposable{
        [Inject] MainView _mainView;
        [Inject] WeatherPresenter _weatherPresenter;
        [Inject] DogPresenter _dogPresenter;
        [Inject] ClickerPresenter _clickerPresenter;

        public UnityAction<Vector2> OnAspectChanged;

        public void Initialize(){
            _mainView.Initialize();
            _mainView.OnTabSelected += OnTabSelected;
            _mainView.OnAspectChanged += OnAspectChangedHandler;

            OnTabSelected(TabType.Clicker);
        }

        public void Dispose(){
            _mainView.OnTabSelected -= OnTabSelected;
            _mainView.OnAspectChanged -= OnAspectChangedHandler;
        }

        public Vector2 GetViewResolution(){
            return _mainView.GetResolution();
        }

        void SetVisibilityView(ITabPresenter tabPresenter, bool isVisible){
            if (isVisible) {
                tabPresenter.Show();
                return;
            }

            tabPresenter.Hide();
        }

        void OnAspectChangedHandler(Vector2 size){
            OnAspectChanged?.Invoke(size);
        }

        void OnTabSelected(TabType type){
            SetVisibilityView(_weatherPresenter, type == TabType.Weather);
            SetVisibilityView(_dogPresenter, type == TabType.Dogs);
            SetVisibilityView(_clickerPresenter, type == TabType.Clicker);
        }
    }
}