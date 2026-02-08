using UnityEngine;

namespace Entities.Player.Configs
{
    [CreateAssetMenu(menuName = "Configs/Entities/Player/" + nameof(ItemsSensorConfig), fileName = nameof(ItemsSensorConfig))]
    public class ItemsSensorConfig : ScriptableObject
    {
        public float Radius => _radius;
        public LayerMask LayerMask => _layerMask;

        [SerializeField] private float _radius;
        [SerializeField] private LayerMask _layerMask;
    }
}