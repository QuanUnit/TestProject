using UnityEngine;
using UnityEngine.InputSystem;

namespace Services.Inventory.Configs
{
    [CreateAssetMenu(menuName = "Configs/Services/Inventory/" + nameof(InventoryConfig), fileName = nameof(InventoryConfig))]
    public class InventoryConfig : ScriptableObject
    {
        public int SlotsCount => _slotsCount;
        public InputActionReference OpenCloseInput => _openCloseInput;
        
        [SerializeField] private int _slotsCount;
        [SerializeField] private InputActionReference _openCloseInput;
    }
}