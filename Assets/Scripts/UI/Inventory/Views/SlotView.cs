using Services.Items;
using UnityEngine.UIElements;

namespace UI.Inventory.Views
{
    [UxmlElement]
    public partial class SlotView : VisualElement
    {
        private VisualElement Icon => _icon ??= this.Q<VisualElement>(classes: "main-icon");
        private Label CountLabel => _countLabel ??= this.Q<Label>(classes: "count");

        private VisualElement _icon;
        private Label _countLabel;
        
        public void SetItem(ItemSignature itemSignature, int count = 1)
        {
            Icon.visible = true;
            Icon.style.backgroundColor = itemSignature.Color;
            
            if (itemSignature.IsStackable == false)
            {
                CountLabel.visible = false;
            }
            else
            {
                CountLabel.visible = true;
                CountLabel.text = count.ToString();
            }
        }

        public void ResetItem()
        {
            Icon.visible = false;
            CountLabel.visible = false;
        }
    }
}