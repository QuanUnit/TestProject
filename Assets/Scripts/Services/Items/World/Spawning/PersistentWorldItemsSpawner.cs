using Environment;
using QCore.Tools.Extensions;
using QCore.Tools.Providers;
using Services.Items.World.Configs;
using UnityEngine;
using Zenject;

namespace Services.Items.World.Spawning
{
    public class PersistentWorldItemsSpawner : IPersistentWorldItemsSpawner
    {
        private PersistentWorldItemsSpawnerConfig Config => _configProvider.Provide();

        [Inject] private IItemsDataStorage _itemsDataStorage;
        [Inject] private IWorldItemFactory _worldItemFactory;
        [Inject] private IDataProvider<PersistentWorldItemsSpawnerConfig> _configProvider;
        [Inject] private IDataProvider<SquareArea> _squareAreProvider;
        
        public void Spawn()
        {
            SquareArea area = _squareAreProvider.Provide();
            int count = Config.ItemsCount;

            for (int i = 0; i < count; i++)
            {
                Vector3 position = area.GetRandomBottomPlanePosition();
                ItemSignature itemSignature = _itemsDataStorage.AllItemsSignatures.GetRandom();
                _worldItemFactory.Create(itemSignature, position);
            }
        }
    }
}