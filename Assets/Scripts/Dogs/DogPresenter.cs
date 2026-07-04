using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Core.Services;
using DefaultNamespace.Weather;
using UnityEngine;

namespace DefaultNamespace.Dogs{
    public class DogPresenter{
        private IDogsView _view;
        CancellationTokenSource _cts;
        readonly IDogsService _service;

        public DogPresenter(IDogsService service, DogsView dogView){
            _service = service;
            _view = dogView;
            _cts = new CancellationTokenSource();
        }

        public async UniTask GetBreeds(){
            var breeds = await _service.GetBreeds(_cts.Token);
            _view.AddDogToList(breeds);
        }
    }
}