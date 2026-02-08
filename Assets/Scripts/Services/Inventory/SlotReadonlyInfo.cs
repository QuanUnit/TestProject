using Services.Items;

namespace Services.Inventory
{
    public readonly struct SlotReadonlyInfo
    {
        public bool IsEmpty => ItemSignature.HasValue == false;
            
        public ItemSignature? ItemSignature { get; }
        public int Amount { get; }

        public SlotReadonlyInfo(ItemSignature? itemSignature, int amount)
        {
            ItemSignature = itemSignature;
            Amount = amount;
        }
    }
    
    public delegate SlotReadonlyInfo SlotInfoRequest(int slotIndex);
}