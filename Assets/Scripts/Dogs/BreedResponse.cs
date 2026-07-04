using System;
using Core.Network;

[Serializable]
public class BreedResponse: AResponse{
    public BreedData[] data;
}

[Serializable]
public class BreedData{
    public string id;
    public BreedAttributes attributes;
}

[Serializable]
public class BreedAttributes{
    public string name;
}