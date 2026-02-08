using System;
using Services.Inventory;
using Services.Items.World;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Entities.Player.Interaction
{
    [RequireComponent(typeof(ItemsSensor))]
    public class ItemsCollector : MonoBehaviour
    {
        public InputAction CollectInputAction => _collectInput.action;
        
        [Inject] private IInventory _inventory;
        
        [SerializeField] private ItemsSensor _sensor;
        [SerializeField] private InputActionReference _collectInput;

        private void OnEnable()
        {
            
            _collectInput.action.performed += InputHandle;
        }

        private void InputHandle(InputAction.CallbackContext context)
        {
            TryCollectItem();
        }

        private void TryCollectItem()
        {
            bool hasItem = _sensor.TryGetNearestItem(a => _inventory.CanPutItem(a.ItemSignature.Id), out WorldItem item);
            
            if(hasItem == false) return;
            
            bool itemAdded = _inventory.TryPutItem(item.ItemSignature.Id);
            if(itemAdded == false) return;
            
            Destroy(item.gameObject);
        }

        public bool CanCollectAnyItem()
        {
            return _sensor.TryGetNearestItem(a => _inventory.CanPutItem(a.ItemSignature.Id), out _);
        }

        private void OnDisable()
        {
            _collectInput.action.performed -= InputHandle;
        }

#if UNITY_EDITOR

        private void OnValidate()
        {
            _sensor ??= GetComponent<ItemsSensor>();
        }

#endif
    }
}