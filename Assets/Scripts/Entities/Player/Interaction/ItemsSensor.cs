using System;
using System.Collections.Generic;
using System.Globalization;
using Entities.Player.Configs;
using Services.Items.World;
using UnityEngine;

namespace Entities.Player.Interaction
{
    public class ItemsSensor : MonoBehaviour
    {
        public event Action<int> ItemsInAreaCountChanged;
        public IReadOnlyList<WorldItem> ItemsInArea => _itemsBuffer;
        
        [SerializeField] private ItemsSensorConfig _config;

        private readonly Collider[] _collidersBuffer = new Collider[7];
        private readonly List<WorldItem> _itemsBuffer = new List<WorldItem>();
        
        private void FixedUpdate()
        {
            Overlap();
        }

        public bool TryGetNearestItem(Predicate<WorldItem> predicate, out WorldItem nearestItem)
        {
            nearestItem = default;
            if (_itemsBuffer.Count == 0) return false;

            float minDistance = float.MaxValue;
            WorldItem nearest = default;

            Vector3 origin = GetOriginPosition();
            
            foreach (var item in _itemsBuffer)
            {
                if(predicate.Invoke(item) == false) continue;
                
                float distance = Vector3.SqrMagnitude(item.transform.position - origin);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = item;
                }
            }

            nearestItem = nearest;
            return nearestItem != default;
        }

        private void Overlap()
        {
            Vector3 origin = GetOriginPosition();
            int count = Physics.OverlapSphereNonAlloc(origin, _config.Radius, _collidersBuffer, _config.LayerMask);

            int previousItemsCount = _itemsBuffer.Count;
            
            _itemsBuffer.Clear();

            for (int i = 0; i < count; i++)
            {
                Collider collider = _collidersBuffer[i];

                if (TryGetItemFrom(collider, out WorldItem item))
                {
                    _itemsBuffer.Add(item);
                }
            }

            int currentItemsCount = _itemsBuffer.Count;

            if (currentItemsCount != previousItemsCount)
            {
                ItemsInAreaCountChanged?.Invoke(currentItemsCount);
            }
        }

        private Vector3 GetOriginPosition()
        {
            return transform.position;
        }

        private bool TryGetItemFrom(Collider collider, out WorldItem worldItem)
        {
            return collider.TryGetComponent(out worldItem);
        }

        private void OnDisable()
        {
            _itemsBuffer.Clear();
        }

#if UNITY_EDITOR

        private void OnDrawGizmosSelected()
        {
            if(_config == null) return;
            
            Vector3 position = GetOriginPosition();

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(position, _config.Radius);
        }

#endif
    }
}