using System.Collections.Generic;

namespace Services.Items.DataSource
{
    public interface IItemsDataSource
    {
        public List<ItemSignature> GetItemsData();
    }
}