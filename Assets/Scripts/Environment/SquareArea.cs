using UnityEngine;
using Random = UnityEngine.Random;

namespace Environment
{
    public class SquareArea : MonoBehaviour
    {
        [SerializeField] private Vector3 _size;

        public Vector3 GetRandomBottomPlanePosition()
        {
            float randomX = Random.Range(-_size.x / 2f, _size.x / 2f);
            float randomZ = Random.Range(-_size.z / 2f, _size.z / 2f);
            Vector3 localPosition = new Vector3(randomX, -_size.y / 2f, randomZ);
        
            return transform.TransformPoint(localPosition);
        }
        
#if UNITY_EDITOR

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, _size);
        }

#endif
    }
}