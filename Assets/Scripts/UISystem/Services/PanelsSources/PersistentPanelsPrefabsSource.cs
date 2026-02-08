using System;
using System.Collections.Generic;
using System.Linq;
using UISystem.Panels;
using UISystem.Services.PanelsSources.Configs;

namespace UISystem.Services.PanelsSources
{
    public class PersistentPanelsPrefabsSource : IPanelsPrefabsSource
    {
        private readonly PersistentPanelsPrefabsSourceConfig _persistentPanelsPrefabsSourceConfig;
        private Dictionary<Type, Panel> _panelsPrefabsMap;
        
        public PersistentPanelsPrefabsSource(PersistentPanelsPrefabsSourceConfig persistentPanelsPrefabsSource)
        {
            _persistentPanelsPrefabsSourceConfig = persistentPanelsPrefabsSource;
        }
        
        public T GetPrefab<T>() where T : Panel
        {
            return (T)GetPrefab(typeof(T));
        }

        public Panel GetPrefab(Type type)
        {
            CreatePanelsPrefabsMapIfEmpty();
            return _panelsPrefabsMap[type];
        }

        private void CreatePanelsPrefabsMapIfEmpty()
        {
            if(_panelsPrefabsMap != null) return;
            
            IReadOnlyList<Panel> prefabs = _persistentPanelsPrefabsSourceConfig.PanelsPrefabs;
            _panelsPrefabsMap = prefabs.ToDictionary(a => a.GetType(), b => b);
        }
    }
}