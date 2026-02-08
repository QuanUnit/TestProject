using Camera.Configs;
using UnityEngine;

namespace Camera
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [SerializeField] private ThirdPersonCameraConfig _config;
    
        private float _currentRotationX;
        private float _currentRotationY;
    
        public void Start()
        {
            _currentRotationX = transform.eulerAngles.y;
            _currentRotationY = transform.eulerAngles.x;
        }
        
        public void SetTarget(Transform newTarget)
        {
            _target = newTarget;
        }

        public void SetInput(Vector2 lookInput)
        {
            UpdateRotation(lookInput);
            UpdatePosition();
        }
    
        void UpdateRotation(Vector2 lookInput)
        {
            _currentRotationX += lookInput.x * _config.HorizontalSensitivity;
            _currentRotationY -= lookInput.y * _config.VerticalSensitivity;
            _currentRotationY = Mathf.Clamp(_currentRotationY, _config.MinVerticalAngle, _config.MaxVerticalAngle);
        
            Quaternion rotation = Quaternion.Euler(_currentRotationY, _currentRotationX, 0);
            transform.rotation = rotation;
        }
    
        void UpdatePosition()
        {
            Vector3 offset = _config.Offset;
            Vector3 desiredPosition = _target.position + transform.rotation * offset;
            transform.position = desiredPosition;
        }
    }
}