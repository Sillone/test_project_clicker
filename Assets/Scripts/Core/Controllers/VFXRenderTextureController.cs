using System;
using UI.Clicker;
using UI.Main;
using UnityEngine;
using Zenject;

namespace Core.Controllers{
    public class VFXRenderTextureController : IInitializable, IDisposable{
        Camera _vfxCamera;
        
        [Inject]ClickerPresenter _clickerPresenter;
        [Inject]MainPresenter _mainPresenter;

        RenderTexture _renderTexture;

        public VFXRenderTextureController(Camera vfxCamera, ClickerPresenter clickerPresenter, MainPresenter mainPresenter){
            _vfxCamera = vfxCamera;
            _clickerPresenter = clickerPresenter;
            _mainPresenter = mainPresenter;
        }


        void ResizeRenderTexture(Vector2 size){
            if (_renderTexture != null)
                _renderTexture.Release();
            
            int width = (int)size.x;
            int height = (int)size.y;
            _renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            _renderTexture.Create();

            _clickerPresenter.SetVFXTexture(_renderTexture);
        
            _vfxCamera.targetTexture = _renderTexture;
            
        }

        public void Initialize(){
            _mainPresenter.OnAspectChanged += ResizeRenderTexture;
            var contentSize = _mainPresenter.GetViewResolution();
            _renderTexture = new RenderTexture((int)contentSize.x, (int)contentSize.y, 16);
        }

        public void Dispose(){
            _mainPresenter.OnAspectChanged -= ResizeRenderTexture;
        }
    }
}