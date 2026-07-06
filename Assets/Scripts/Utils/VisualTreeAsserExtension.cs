using UnityEngine.UIElements;

namespace Utils{
    public static class VisualTreeAssetExtensions{
        public static TemplateContainer InstantiateFullSize(this VisualTreeAsset asset){
            var root = asset.Instantiate();
            root.style.flexGrow = 1;
            root.style.alignSelf = Align.Stretch;
            return root;
        }

        public static TemplateContainer InstatiateWithAbsolute(this VisualTreeAsset asset){
            var root = asset.Instantiate();
            root.StretchToParentSize();
            root.style.position = Position.Absolute;
            return root;
        }
    }
}