using UnityEngine;

namespace Services.Items.World
{
    [RequireComponent(typeof(MeshRenderer))]
    public class WorldItemView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;

        public void SetView(Color color)
        {
            _meshRenderer.material.color = color;
        }
        
#if UNITY_EDITOR

        private void OnValidate()
        {
            _meshRenderer ??= GetComponent<MeshRenderer>();
        }

#endif
    }
}