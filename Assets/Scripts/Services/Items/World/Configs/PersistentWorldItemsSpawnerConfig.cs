using UnityEngine;

namespace Services.Items.World.Configs
{
    [CreateAssetMenu(menuName = "Configs/Services/Items/" + nameof(PersistentWorldItemsSpawnerConfig), fileName = nameof(PersistentWorldItemsSpawnerConfig))]
    public class PersistentWorldItemsSpawnerConfig : ScriptableObject
    {
        public int ItemsCount => _itemsCount;

        [SerializeField] private int _itemsCount;
    }
}