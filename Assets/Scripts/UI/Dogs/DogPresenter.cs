using System.Threading;
using Core.Network.Responses;
using Core.Services;
using Core.Shared;
using Cysharp.Threading.Tasks;
using UI.Loader;
using UI.Overlay;
using UnityEngine.UIElements;

namespace UI.Dogs{
    public class DogPresenter : ITabPresenter{
        IDogsView _view;
        CancellationTokenSource _cts;

        readonly IDogsService _dogsService;
        readonly IPopUpService _popUpService;
        readonly ILoaderProvider _loaderProvider;

        public DogPresenter(IDogsService dogsService, DogsView dogView, IPopUpService popUpService,
            ILoaderProvider loaderProvider){
            _dogsService = dogsService;
            _popUpService = popUpService;
            _loaderProvider = loaderProvider;
            _view = dogView;
            _view.OnDogSelected += OnDogSelected;
        }

        async UniTask GetBreeds(){
            var loader = _loaderProvider.Get(LoaderId.Tab);
            loader.AttachTo(_view.Root.Q<VisualElement>("DogLoaderHolder"));
            var breeds = await _dogsService.GetBreeds(_cts.Token);
            loader.Detach();
            _view.AddDogToList(breeds);
        }

        void OnDogSelected(string id){
            ShowDogInfo(id).Forget();
        }

        async UniTask ShowDogInfo(string id){
            if (_cts.Token.CanBeCanceled) {
                _cts.Cancel();
                _cts.Dispose();
                _cts = new CancellationTokenSource();
            }

            var loaderView = _loaderProvider.Get(LoaderId.Tab);
            loaderView.AttachTo(_view.GetLoaderHolderById(id));
            var descriptionByID = await GetBreedDescriptionByID(id);
            var atrb = descriptionByID.data.attributes;

            loaderView.Detach();
            _popUpService.ShowPopUp(new PopUpContent(atrb.name, atrb.description));
            _view.OnFreeSpaceLoaderClicked += OnFreeSpaceLoaderClicked;
            _view.SetPickingModTabLoaderHolder(true);
        }

        void OnFreeSpaceLoaderClicked(){
            _popUpService.HidePopUp();
            _view.SetPickingModTabLoaderHolder(false);
            _view.OnFreeSpaceLoaderClicked -= OnFreeSpaceLoaderClicked;
        }

        async UniTask<BreedDescriptionResponse> GetBreedDescriptionByID(string id){
            var description = await _dogsService.GetBreedDescriptionById(id, _cts.Token);

            return description;
        }

        public void Show(){
            if (_view.Root.style.display == DisplayStyle.Flex) {
                return;
            }

            _view.Show();
            _cts = new CancellationTokenSource();
            GetBreeds().Forget();
        }

        public void Hide(){
            if (_view.Root.style.display == DisplayStyle.None) {
                return;
            }

            _cts.Cancel();
            _cts.Dispose();

            _popUpService.HidePopUp();
            _view.Hide();
        }
    }
}