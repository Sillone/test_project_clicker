using UnityEngine;

namespace Core.Data{
    [CreateAssetMenu(fileName = "NetworkConfig", menuName = "Configs/NetworkConfig")]
    public class NetworkConfig: ScriptableObject{
        public string BreedUrl => _breedUrl;
        public string BreedDescriptionUrl => _breedDescriptionUrl;
        public string WeatherUrl => _weatherUrl;

        [SerializeField] string _breedUrl = "https://dogapi.dog/api/v2/breeds?page%5Bnumber%5D=1&page%5Bsize%5D=10&fields%5Bbreed%5D=name";
        [SerializeField] string _breedDescriptionUrl = "https://dogapi.dog/api/v2/breeds/";
        
        [SerializeField] string _weatherUrl = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";
    }
}