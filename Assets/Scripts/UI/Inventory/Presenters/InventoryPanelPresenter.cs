using Services;
using Services.Inventory;
using Services.Items;
using Services.Items.World.Spawning;
using Services.Pointer;
using UI.Inventory.Views;
using UISystem.Presenters;
using Zenject;

namespace UI.Inventory.Presenters
{
    public class InventoryPanelPresenter : PanelPresenter<InventoryPanel>
    {
        [Inject] private IControlsService _controlsService;
        [Inject] private IInventory _inventory;
        [Inject] private IPointerService _pointerService;
        [Inject] private IDroppedItemsSpawner _droppedItemsSpawner;

        private DragAndDropSystem _dragAndDropSystem;
        
        protected override void StartPresentingInternal()
        {
            _controlsService.TogglePlayerControls(false);
            _pointerService.ChangePointerVisible(true);
            
            Panel.SetSlotsCount(_inventory.SlotsCount);
            SetPersistentSlots();
            
            _inventory.SlotChanged += SlotChangeHandle;

            _dragAndDropSystem = new DragAndDropSystem();
            _dragAndDropSystem.Init(Panel.Slots, Panel.DraggableItemAsset, Panel.RootElement, GetSlotInfo);
            _dragAndDropSystem.DragAndDropExecuted += DragAndDropExecuteHandle;
            _dragAndDropSystem.SingleDropExecuted += SingleDropExecuteHandle;
        }

        private void SingleDropExecuteHandle(int slotIndex)
        {
            DropItem(slotIndex);
        }

        private void DragAndDropExecuteHandle(int slotIndexFrom, int slotIndexTo)
        {
            if (slotIndexTo == -1)
            {
                DropItem(slotIndexFrom, true);
                return;
            }
            
            _inventory.TryReplaceItemFromTo(slotIndexFrom, slotIndexTo);
        }

        private void DropItem(int slotIndex, bool dropAll = false)
        {
            int amount = 1;

            if (dropAll)
            {
                SlotReadonlyInfo slotInfo = _inventory.GetSlotInfo(slotIndex);
                amount = slotInfo.Amount;
            }
            
            bool isRemoved = _inventory.TryRemoveItemAt(slotIndex, out ItemSignature itemSignature, amount);

            if (isRemoved)
            {
                _droppedItemsSpawner.Spawn(itemSignature, amount);
            }
        }

        private void SetPersistentSlots()
        {
            for (int i = 0; i < _inventory.SlotsCount; i++)
            {
                SlotReadonlyInfo info = _inventory.GetSlotInfo(i);
                SlotChangeHandle(i, info);
            }
        }

        private void SlotChangeHandle(int slotIndex, SlotReadonlyInfo info)
        {
            Panel.SetSlotView(slotIndex, info);
        }
        
        private SlotReadonlyInfo GetSlotInfo(int slotIndex)
        {
            return _inventory.GetSlotInfo(slotIndex);
        }

        protected override void StopPresentingInternal()
        {
            _dragAndDropSystem.DragAndDropExecuted -= DragAndDropExecuteHandle;
            _dragAndDropSystem.SingleDropExecuted -= SingleDropExecuteHandle;

            _dragAndDropSystem.Dispose();
            _dragAndDropSystem = null;

            _controlsService.TogglePlayerControls(true);
            _pointerService.ChangePointerVisible(false);
            
            _inventory.SlotChanged -= SlotChangeHandle;
        }
    }
}