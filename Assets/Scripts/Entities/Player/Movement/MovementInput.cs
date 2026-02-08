using UnityEngine;
using UnityEngine.InputSystem;

namespace Entities.Player.Movement
{
    [RequireComponent(typeof(Movement))]
    public class MovementInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference _movementInput;
        [SerializeField] private Movement _movement;

        private void Update()
        {
            Vector2 input = _movementInput.action.ReadValue<Vector2>();
            Vector3 motion = new Vector3(input.x, 0f, input.y);
            motion.Normalize();

            float delta = Time.deltaTime;
            _movement.MoveInDirection(motion, delta);
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _movement ??= GetComponent<Movement>();
        }

#endif
    }
}