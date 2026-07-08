using System.Collections.Generic;
using Core.Network.Responses;
using Core.Shared;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Utils;
using Zenject;

namespace UI.Dogs{
    public class DogsView : IDogsView{
        public bool IsShown => _root.style.display == DisplayStyle.Flex;
        public UnityAction<string> OnDogSelected { get; set; }

        VisualTreeAsset _dogRow;
        VisualElement _root;
        VisualElement _listView;
        VisualElement _loaderHolder;
        
        Dictionary<string, VisualElement> _breedDictionary;

        DogsView([Inject(Id = "DogsUI")] VisualTreeAsset dogView, [Inject(Id = "DogsRowUI")] VisualTreeAsset dogRow){
            _root = dogView.InstantiateFullSize();
            _dogRow = dogRow;
            _listView = _root.Q<ScrollView>("DogsList");
            _loaderHolder = _root.Q<VisualElement>("DogLoaderHolder");
            _breedDictionary = new Dictionary<string, VisualElement>();
            _root.style.display = DisplayStyle.None;
        }

        public void AddDogToList(BreedResponse breeds){
            var count = 0;
            foreach (var breed in breeds.data) {
                count++;
                var newDogRow = _dogRow.Instantiate();

                newDogRow.Q<Label>("BreedName").text = breed.attributes.name;
                newDogRow.Q<Label>("Count").text = count.ToString();
                newDogRow.RegisterCallback<ClickEvent>((c) => OnDogSelected?.Invoke(breed.id));
                _listView.contentContainer.Add(newDogRow);
                _breedDictionary.Add(breed.id, newDogRow);
            }
        }

        public VisualElement GetLoaderHolderById(string id){
            return _breedDictionary[id].Q<VisualElement>("BreedRowLoaderHolder");
        }

        public VisualElement GetTabLoaderHolder(){
            return _loaderHolder;
        }

        public VisualElement GetRoot(){
            return _root;
        }

        public void Show(){
            _root.style.display = DisplayStyle.Flex;
        }

        public void Hide(){
            _breedDictionary.Clear();
            _listView.Clear();
            _root.style.display = DisplayStyle.None;
        }
    }
}