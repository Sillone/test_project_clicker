using System.Collections.Generic;
using Core.Network.Responses;
using Core.Shared;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Dogs{
    public class DogsView : IDogsView{
        public VisualElement Root { get; }
        public UnityAction<string> OnDogSelected { get; set; }
        public UnityAction OnFreeSpaceLoaderClicked { get; set; }
       
        Dictionary<string, VisualElement> _breedDictionary;
        VisualTreeAsset _dogRow;
        VisualElement _listView;
        VisualElement _loaderHolder;

        DogsView([Inject(Id = "DogsUI")] VisualTreeAsset dogView, [Inject(Id = "DogsRowUI")] VisualTreeAsset dogRow){
            Root = dogView.InstantiateFullSize();
            _dogRow = dogRow;
            _listView = Root.Q<ScrollView>("DogsList");
            _loaderHolder = Root.Q<VisualElement>("DogLoaderHolder");
            _breedDictionary = new Dictionary<string, VisualElement>();
            Root.style.display = DisplayStyle.None;
        }

        public void AddDogToList(BreedResponse breeds){
            var count = 0;
            foreach (var breed in breeds.data) {
                count++;
                var newDogRow = _dogRow.Instantiate();

                newDogRow.Q<Label>("BreedName").text = breed.attributes.name;
                newDogRow.Q<Label>("Count").text = count.ToString();
                newDogRow.RegisterCallback<ClickEvent>((c) => OnDogSelected?.Invoke(breed.id));
                _loaderHolder.RegisterCallback<ClickEvent>((c) => OnFreeSpaceLoaderClicked?.Invoke());
                _listView.contentContainer.Add(newDogRow);
                _breedDictionary.Add(breed.id, newDogRow);
            }
        }

        public VisualElement GetLoaderHolderById(string id){
            return _breedDictionary[id].Q<VisualElement>("BreedRowLoaderHolder");
        }

        public void SetPickingModTabLoaderHolder(bool isSelectable){
            if (isSelectable) {
                _loaderHolder.pickingMode = PickingMode.Position;
                return;
            }

            _loaderHolder.pickingMode = PickingMode.Ignore;
        }

        public void Show(){
            Root.style.display =  DisplayStyle.Flex;
        }

        public void Hide(){
            _breedDictionary.Clear();
            _listView.Clear();
            Root.style.display =  DisplayStyle.None;
        }
    }
}