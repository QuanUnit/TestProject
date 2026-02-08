using UnityEngine;

namespace Services.Items.DataSource.Configs
{
    [CreateAssetMenu(menuName = "Configs/Services/Items/DataSource/" + nameof(FromJsonItemsDataSourceConfig), 
        fileName = nameof(FromJsonItemsDataSourceConfig))]
    public class FromJsonItemsDataSourceConfig : ScriptableObject
    {
        public TextAsset JsonFile => _jsonFile;
        
        [SerializeField] private TextAsset _jsonFile;
    }
}