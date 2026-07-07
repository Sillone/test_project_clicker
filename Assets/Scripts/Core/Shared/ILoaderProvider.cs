using UI.Loader;

namespace Core.Shared{
    public interface ILoaderProvider{
        LoaderView Get(LoaderId id);
    }
}