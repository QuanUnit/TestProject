using System.Collections.Generic;
using Entities.Player;
using QCore.Tools.Providers;
using Services.Items.World.Configs;
using UnityEngine;
using Zenject;

namespace Services.Items.World.Spawning
{
    public class DroppedItemsSpawner : IDroppedItemsSpawner
    {
        private Player Player => _playerProvider.Provide();
        private DroppedItemsSpawnerConfig Config => _configProvider.Provide();
        
        [Inject] private IWorldItemFactory _worldItemFactory;
        [Inject] private IDataProvider<Player> _playerProvider;
        [Inject] private IDataProvider<DroppedItemsSpawnerConfig> _configProvider;
        
        public List<WorldItem> Spawn(ItemSignature itemSignature, int amount = 1)
        {
            List<WorldItem> result = new List<WorldItem>(amount);
            Transform playerTransform = Player.transform;
            
            for (int i = 0; i < amount; i++)
            {
                Vector3 position = GetRandomPositionInSector(playerTransform.position, playerTransform.forward);
                WorldItem item = _worldItemFactory.Create(itemSignature, position);
                
                result.Add(item);
            }

            return result;
        }
        
        private Vector3 GetRandomPositionInSector(Vector3 center, Vector3 forwardDirection)
        {
            float baseAngle = Mathf.Atan2(forwardDirection.x, forwardDirection.z) * Mathf.Rad2Deg;
    
            float randomAngle = Random.Range(-Config.Angle / 2f, Config.Angle / 2f);
            float totalAngle = baseAngle + randomAngle;
            float angleRad = totalAngle * Mathf.Deg2Rad;

            float radius = Config.Radius;
    
            float x = Mathf.Sin(angleRad) * radius;
            float z = Mathf.Cos(angleRad) * radius;
    
            return new Vector3(
                center.x + x,
                center.y,
                center.z + z
            );
        }
    }
}