using UnityEngine;
using UnityEngine.Serialization;

namespace Services.Items.World.Configs
{
    [CreateAssetMenu(menuName = "Configs/Services/Items/" + nameof(WorldItemConfig), fileName = nameof(WorldItemConfig))]
    public class WorldItemConfig : ScriptableObject
    {
        public WorldItem Prefab => _prefab;
        
        [SerializeField] private WorldItem _prefab;
    }
}