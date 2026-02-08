using UnityEngine;

namespace Entities.Player.Configs
{
    [CreateAssetMenu(menuName = "Configs/Entities/Player/" + nameof(PlayerConfig), fileName = nameof(PlayerConfig))]
    public class PlayerConfig : ScriptableObject
    {
        public Player PlayerPrefab => _playerPrefab;
        public float MovementSpeed => _movementSpeed;

        [SerializeField] private Player _playerPrefab;
        [SerializeField] private float _movementSpeed;
    }
}