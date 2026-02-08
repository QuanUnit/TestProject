using System.Collections.Generic;
using UISystem.Panels;
using UnityEngine;

namespace UISystem.Services.PanelsSources.Configs
{
    [CreateAssetMenu(menuName = "Configs/UI/" + nameof(PersistentPanelsPrefabsSourceConfig), fileName = nameof(PersistentPanelsPrefabsSourceConfig))]
    public class PersistentPanelsPrefabsSourceConfig : ScriptableObject
    {
        public IReadOnlyList<Panel> PanelsPrefabs => _panelsPrefabs;
        
        [SerializeField] private List<Panel> _panelsPrefabs;
    }
}