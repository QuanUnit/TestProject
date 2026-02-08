using QCore.Tools.Providers;
using Services.Items.World.Configs;
using UnityEngine;
using Zenject;

namespace Services.Items.World.Spawning
{
    public class WorldItemFactory : IWorldItemFactory
    {
        private WorldItemConfig Config => _configProvider.Provide();
        
        [Inject] private IDataProvider<WorldItemConfig> _configProvider;

        public WorldItem Create(ItemSignature itemSignature, Vector3 position)
        {
            WorldItem prefab = Config.Prefab;
            float yRotation = Random.Range(0, 360f);
            Quaternion rotation = Quaternion.Euler(0, yRotation, 0);
            
            WorldItem item = Object.Instantiate(prefab, position, rotation);
            item.Init(itemSignature);

            return item;
        }
    }
}