using System.Threading;
using DefaultNamespace.Weather;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace DefaultNamespace.Dogs{
    public class DogsView : IDogsView{
        public VisualElement Root { get; }
        VisualTreeAsset _dogLine;
        VisualElement _listView;

        DogsView([Inject(Id = "DogsView")] VisualTreeAsset dogView, [Inject(Id = "DogsLine")] VisualTreeAsset dogLine){
            Root = dogView.Instantiate();
            _dogLine = dogLine;
            _listView = Root.Q<ScrollView>("DogsList");
        }

        public void AddDogToList(BreedResponse breeds){
            Debug.Log("DogView :: AddDogsToList");
            foreach (var breed in breeds.data) {
                var newDogLine = _dogLine.Instantiate();
                newDogLine.Q<Label>("BreedName").text = breed.attributes.name;
                _listView.contentContainer.Add(newDogLine);
            }
        }
    }
}