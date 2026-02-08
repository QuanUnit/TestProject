using UnityEngine;

namespace Services.Items.World
{
    public class WorldItem : MonoBehaviour
    {
        public ItemSignature ItemSignature { get; private set; }
        
        [SerializeField] private WorldItemView _view;

        public void Init(ItemSignature itemSignature)
        {
            ItemSignature = itemSignature;
            _view.SetView(itemSignature.Color);
        }
    }
}