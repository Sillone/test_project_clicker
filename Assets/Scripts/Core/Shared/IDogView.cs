using Core.Network.Responses;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace Core.Shared{
    public interface IDogsView : ITabView{
        UnityAction<string> OnDogSelected { get; set; }
        public UnityAction OnFreeSpaceLoaderClicked { get; set; }
        public void AddDogToList(BreedResponse breeds);
        public VisualElement GetLoaderHolderById(string id);
        public void SetPickingModTabLoaderHolder(bool isSelectable);
    }
}