using UnityEngine;

namespace Services.Items.World.Configs
{
    [CreateAssetMenu(menuName = "Configs/Services/Items/" + nameof(DroppedItemsSpawnerConfig), fileName = nameof(DroppedItemsSpawnerConfig))]
    public class DroppedItemsSpawnerConfig : ScriptableObject
    {
        public float Radius => _radius;
        public float Angle => _angle;
        
        [SerializeField] private float _radius;
        [SerializeField] private float _angle;
    }
}