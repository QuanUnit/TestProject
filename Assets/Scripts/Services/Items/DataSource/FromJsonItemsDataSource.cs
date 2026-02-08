using System.Collections.Generic;
using QCore.Tools.Providers;
using Services.Items.DataSource.Configs;
using UnityEngine;
using Zenject;

namespace Services.Items.DataSource
{
    public class FromJsonItemsDataSource : IItemsDataSource
    {
        private FromJsonItemsDataSourceConfig Config => _configProvider.Provide();
        
        [Inject] private IDataProvider<FromJsonItemsDataSourceConfig> _configProvider;
        
        public List<ItemSignature> GetItemsData()
        {
            string jsonText = Config.JsonFile.text;
            ItemsSignaturesBundle result = JsonUtility.FromJson<ItemsSignaturesBundle>(jsonText);

            return result.Items;
        }
    }
}