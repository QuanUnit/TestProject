using Entities.Player;
using Entities.Player.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Camera
{
    [RequireComponent(typeof(Movement))]
    public class ThirdPersonCameraInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference _movementInput;
        [SerializeField] private Transform _followingOrigin;
        [SerializeField] private ThirdPersonCamera _camera;
        [SerializeField] private Movement _movement;

        private void Awake()
        {
            _camera.SetTarget(_followingOrigin);
        }
        
        private void LateUpdate()
        {
            Vector2 input = _movementInput.action.ReadValue<Vector2>();
            _camera.SetInput(input);
            
            _movement.RotateAlong(_camera.transform.forward);
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _movement ??= GetComponent<Movement>();
        }

#endif
    }
}