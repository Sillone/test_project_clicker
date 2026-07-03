namespace Core.Network{
    using System.Threading;
    using Cysharp.Threading.Tasks;

    public interface IHttpService{
        UniTask<string> Get(string url, CancellationToken cancellationToken);
    }
}