using System;
using System.Collections.Generic;
using QCore.Tools.Identifiers;
using Services.Items.DataSource;
using Zenject;

namespace Services.Items
{
    public class ItemsDataStorage : IItemsDataStorage
    {
        public IEnumerable<ItemSignature> AllItemsSignatures => _itemsSignaturesMap.Values;
        
        [Inject] private IItemsDataSource _itemsDataSource;
        
        private readonly Dictionary<QGuid, ItemSignature> _itemsSignaturesMap = new Dictionary<QGuid, ItemSignature>();

        public void Init()
        {
            foreach (var itemSignature in _itemsDataSource.GetItemsData())
            {
                _itemsSignaturesMap[itemSignature.Id] = itemSignature;
            }
        }

        public bool TryGetItemSignature(QGuid itemId, out ItemSignature itemSignature)
        {
            return _itemsSignaturesMap.TryGetValue(itemId, out itemSignature);
        }
    }
}