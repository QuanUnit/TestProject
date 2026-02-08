using System.Collections.Generic;
using QCore.Tools.Identifiers;

namespace Services.Items
{
    public interface IItemsDataStorage
    {
        public IEnumerable<ItemSignature> AllItemsSignatures { get; }
        
        public void Init();
        public bool TryGetItemSignature(QGuid itemId, out ItemSignature itemSignature);
    }
}