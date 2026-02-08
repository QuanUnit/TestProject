using System;
using UISystem.Panels;

namespace UISystem.Services.PanelsSources
{
    public interface IPanelsPrefabsSource
    {
        public T GetPrefab<T>() where T : Panel;
        public Panel GetPrefab(Type type);
    }
}