using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class Test : MonoBehaviour
{
    [Inject]
    private TestService _testService;

    private void Start()
    {
        _testService.Print();
    }
}