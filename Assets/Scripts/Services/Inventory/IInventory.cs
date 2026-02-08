using QCore.Tools.Identifiers;
using Services.Items;

namespace Services.Inventory
{
    public interface IInventory
    {
        public event InventorySlotChangeHandler SlotChanged;
        
        public int SlotsCount { get; }
        
        public void Init();
        public bool TryReplaceItemFromTo(int slotIndexFrom, int slotIndexTo);
        public bool CanPutItem(QGuid itemId, int amount = 1);
        public bool TryPutItem(QGuid itemId, int amount = 1);
        public bool TryPutItemAt(QGuid itemId, int slotIndex, int amount = 1);
        public bool TryRemoveItemAt(int slotIndex, out ItemSignature itemSignature, int amount = 1);
        public SlotReadonlyInfo GetSlotInfo(int slotIndex);
    }

    public delegate void InventorySlotChangeHandler(int slotIndex, SlotReadonlyInfo info);
}