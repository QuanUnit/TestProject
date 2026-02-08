using UnityEngine;

namespace Camera.Configs
{
    [CreateAssetMenu(menuName = "Configs/Camera/" + nameof(ThirdPersonCameraConfig), fileName = nameof(ThirdPersonCameraConfig))]
    public class ThirdPersonCameraConfig : ScriptableObject
    {
        public float HorizontalSensitivity => _horizontalSensitivity;
        public float VerticalSensitivity => _verticalSensitivity;
        public float MinVerticalAngle => _minVerticalAngle;
        public float MaxVerticalAngle => _maxVerticalAngle;
        public Vector3 Offset => _offset;
        
        [SerializeField] private float _horizontalSensitivity = 0.2f;
        [SerializeField] private float _verticalSensitivity = 0.2f;
        [SerializeField] private float _minVerticalAngle = -30f;
        [SerializeField] private float _maxVerticalAngle = 70f;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 1.5f, -3f);
    }
}