using Entities.Player.Configs;
using UnityEngine;

namespace Entities.Player.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class Movement : MonoBehaviour
    {
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private PlayerConfig _playerConfig;

        public void MoveInDirection(Vector3 direction, float deltaTime)
        {
            direction.Normalize();

            float moveSpeed = _playerConfig.MovementSpeed;
            
            Vector3 localMotion = direction * (moveSpeed * deltaTime);
            Vector3 worldMotion = transform.TransformDirection(localMotion);

            _characterController.Move(worldMotion);
        }

        public void RotateAlong(Vector3 direction)
        {
            direction.y = 0;
            transform.forward = direction;
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _characterController ??= GetComponent<CharacterController>();
        }

#endif
    }
}