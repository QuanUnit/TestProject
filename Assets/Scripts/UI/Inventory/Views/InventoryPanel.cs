using System.Collections.Generic;
using Services.Inventory;
using UISystem.Panels;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Inventory.Views
{
    public class InventoryPanel : Panel
    {
        public IReadOnlyList<SlotView> Slots => _slots;
        public VisualTreeAsset DraggableItemAsset => _draggableItemAsset;
        
        [SerializeField] private VisualTreeAsset _slotAsset;
        [SerializeField] private VisualTreeAsset _draggableItemAsset;

        private VisualElement _slotsContainer;

        private List<SlotView> _slots = new List<SlotView>();
        
        protected override void ShowHandle()
        {
            _slotsContainer = RootElement.Q<VisualElement>(classes: "inventory-container");
        }

        public void SetSlotsCount(int slotsCount)
        {
            ClearSlots();

            for (int i = 0; i < slotsCount; i++)
            {
                SlotView slotView = CreateSlot(i);

                _slots.Add(slotView);
            }
        }

        private SlotView CreateSlot(int index)
        {
            TemplateContainer templateContainer = _slotAsset.CloneTree();
            _slotsContainer.Add(templateContainer);
            
            SlotView slotView = templateContainer.Q<SlotView>();
            
            slotView.name = $"Slot_{index}";
            slotView.ResetItem();

            return slotView;
        }

        public void SetSlotView(int slotIndex, SlotReadonlyInfo slotReadonlyInfo)
        {
            SlotView slotView = _slots[slotIndex];

            if (slotReadonlyInfo.IsEmpty)
            {
                slotView.ResetItem();
                return;
            }
            
            slotView.SetItem(slotReadonlyInfo.ItemSignature.Value, slotReadonlyInfo.Amount);
        }

        private void ClearSlots()
        {
            _slotsContainer.Clear();
            _slots.Clear();
        }
    }
}