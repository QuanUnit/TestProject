using System.Collections.Generic;
using QCore.Tools.Identifiers;
using QCore.Tools.Providers;
using Services.Inventory.Configs;
using Services.Items;
using Zenject;

namespace Services.Inventory
{
    public class Inventory : IInventory
    {
        public event InventorySlotChangeHandler SlotChanged;
        public int SlotsCount => _slots.Count;

        private InventoryConfig Config => _configProvider.Provide();

        [Inject] private IDataProvider<InventoryConfig> _configProvider;
        [Inject] private IItemsDataStorage _itemsDataStorage;

        private readonly List<Slot> _slots = new List<Slot>();

        public void Init()
        {
            for (int i = 0; i < Config.SlotsCount; i++)
            {
                Slot slot = new Slot();
                _slots.Add(slot);
            }
        }

        public bool TryReplaceItemFromTo(int slotIndexFrom, int slotIndexTo)
        {
            Slot slotFrom = _slots[slotIndexFrom];
            Slot slotTo = _slots[slotIndexTo];

            slotFrom.TryGetItem(out ItemSignature itemSignatureFrom);
            slotTo.TryGetItem(out ItemSignature itemSignatureTo);

            slotFrom.TryGetAmount(out int amountFrom);
            slotTo.TryGetAmount(out int amountTo);
            
            slotTo.Clear();
            slotFrom.Clear();

            slotTo.TryPutItem(itemSignatureFrom, amountFrom);
            slotFrom.TryPutItem(itemSignatureTo, amountTo);

            SlotChanged?.Invoke(slotIndexFrom, GetSlotInfo(slotFrom));
            SlotChanged?.Invoke(slotIndexTo, GetSlotInfo(slotTo));
            
            return true;
        }

        public bool CanPutItem(QGuid itemId, int amount = 1)
        {
            return CanPutItemInternal(itemId, out _, out _, out _, amount);
        }

        public bool TryPutItem(QGuid itemId, int amount = 1)
        {
            if (CanPutItemInternal(itemId, out ItemSignature itemSignature, 
                    out Slot slot, out int slotIndex, amount) == false) return false;

            bool itemPut = slot.TryPutItem(itemSignature, amount);
            if (itemPut == false) return false;

            SlotChanged?.Invoke(slotIndex, GetSlotInfo(slot));
            return true;
        }

        private bool CanPutItemInternal(QGuid itemId, out ItemSignature itemSignature, out Slot slot, out int slotIndex, int amount = 1)
        {
            itemSignature = default;
            slot = default;
            slotIndex = -1;
            
            bool hasItemSignature = _itemsDataStorage.TryGetItemSignature(itemId, out itemSignature);
            if (hasItemSignature == false) return false;

            bool hasSlot = TryGetFirstAvailableSlotFor(itemSignature, out slot, out slotIndex, amount);
            if (hasSlot == false) return false;

            return slot.CanPutItem(itemSignature, amount);
        }

        public bool TryPutItemAt(QGuid itemId, int slotIndex, int amount = 1)
        {
            bool hasItemSignature = _itemsDataStorage.TryGetItemSignature(itemId, out ItemSignature itemSignature);
            if (hasItemSignature == false) return false;

            Slot slot = _slots[slotIndex];
            
            bool itemPut = slot.TryPutItem(itemSignature, amount);
            if (itemPut == false) return false;

            SlotChanged?.Invoke(slotIndex, GetSlotInfo(slot));
            return true;
        }

        public bool TryRemoveItemAt(int slotIndex, out ItemSignature itemSignature, int amount = 1)
        {
            Slot slot = _slots[slotIndex];

            bool removed = slot.TryRemoveItem(out itemSignature, amount);
            if (removed == false) return false;

            SlotChanged?.Invoke(slotIndex, GetSlotInfo(slot));
            
            return true;
        }

        public SlotReadonlyInfo GetSlotInfo(int slotIndex)
        {
            Slot slot = _slots[slotIndex];
            return GetSlotInfo(slot);
        }

        private SlotReadonlyInfo GetSlotInfo(Slot slot)
        {
            return new SlotReadonlyInfo(slot.ItemSignature, slot.Amount);
        }

        private bool TryGetFirstAvailableSlotFor(ItemSignature itemSignature, out Slot slot, out int slotIndex, int amount = 1)
        {
            slot = default;
            slotIndex = -1;
            
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slotInternal = _slots[i];

                bool canPut = slotInternal.CanPutItem(itemSignature, amount);
                
                if(canPut == false) continue;

                bool isSameItem = slotInternal.TryGetItem(out ItemSignature slotItem) && slotItem == itemSignature;

                if (slot == default)
                {
                    slot = slotInternal;
                    slotIndex = i;
                    continue;
                }

                if (isSameItem == true)
                {
                    slot = slotInternal;
                    slotIndex = i;
                    return true;
                }
            }

            return slot != default;
        }

        private class Slot
        {
            public ItemSignature? ItemSignature => _itemSignature;
            public int Amount => _amount;
            public bool HasItem => !IsEmpty;
            public bool IsEmpty => _itemSignature.HasValue == false || _amount == 0;

            private ItemSignature? _itemSignature;
            private int _amount;

            public bool TryGetItem(out ItemSignature itemSignature)
            {
                itemSignature = default;

                if (IsEmpty) return false;

                itemSignature = _itemSignature.Value;
                return true;
            }

            public bool TryGetAmount(out int amount)
            {
                amount = 0;
                if (IsEmpty) return false;

                amount = _amount;
                return true;
            }

            public bool TryPutItem(ItemSignature itemSignature, int amount = 1)
            {
                bool canPut = CanPutItem(itemSignature, amount);

                if (canPut == false) return false;

                _itemSignature = itemSignature;
                _amount += amount;

                return true;
            }

            public bool CanPutItem(ItemSignature itemSignature, int amount = 1)
            {
                if (amount <= 0) return false;
                
                int stackSize = itemSignature.StackSize;

                if (itemSignature.IsStackable == false)
                {
                    stackSize = 1;
                }

                int estimatedAmount = _amount + amount;
                if (estimatedAmount > stackSize) return false;

                if (IsEmpty)
                {
                    return true;
                }

                if (_itemSignature.Value != itemSignature) return false;

                return true;
            }

            public bool TryRemoveItem(out ItemSignature itemSignature, int amount = 1)
            {
                itemSignature = default;
                if (CanRemoveItem(amount) == false) return false;

                itemSignature = _itemSignature.Value;
                _amount -= amount;

                if (_amount <= 0)
                {
                    Clear();
                }

                return true;
            }

            public bool CanRemoveItem(int amount = 1)
            {
                if (amount <= 0) return false;
                if (IsEmpty) return false;
                if (_amount < amount) return false;

                return true;
            }

            public void Clear()
            {
                _amount = 0;
                _itemSignature = default;
            }
        }
    }
}