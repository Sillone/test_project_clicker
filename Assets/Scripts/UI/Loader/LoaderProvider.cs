using System.Collections.Generic;
using Core.Shared;
using UnityEngine.UIElements;
using Zenject;

namespace UI.Loader{
    public class LoaderProvider : ILoaderProvider{
        readonly Dictionary<LoaderId, LoaderView> _loaders;

        public LoaderProvider([Inject(Id = "LoaderUI")]VisualTreeAsset template){
            _loaders = new Dictionary<LoaderId, LoaderView>
            {
                { LoaderId.Tab, new LoaderView(template) },
                { LoaderId.Row, new LoaderView(template) }
            };
        }

        public LoaderView Get(LoaderId id) => _loaders[id];
    }
}