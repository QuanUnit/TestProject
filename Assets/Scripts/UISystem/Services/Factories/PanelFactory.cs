using System;
using UISystem.Panels;
using UISystem.Services.PanelsSources;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UISystem.Services.Factories
{
    public class PanelFactory : IPanelFactory
    {
        private readonly IPanelsPrefabsSource _panelsPrefabsSource;

        public PanelFactory(IPanelsPrefabsSource panelsPrefabsSource)
        {
            _panelsPrefabsSource = panelsPrefabsSource;
        }
        
        public T Create<T>(Transform root) where T : Panel
        {
            return (T)Create(typeof(T), root);
        }

        public Panel Create(Type type, Transform root)
        {
            Panel prefab = _panelsPrefabsSource.GetPrefab(type);
            return Object.Instantiate(prefab, root);
        }
    }
}