using System;
using Core.Shared;

namespace Core.Network.Responses{
    [Serializable]
    public class BreedDescriptionResponse : AResponse{
        public BreedDescriptionData data;
    }

    [Serializable]
    public class BreedDescriptionData{
        public Attributes attributes;
    }

    [Serializable]
    public class Attributes{
        public string name;
        public string description;
       
    }
}