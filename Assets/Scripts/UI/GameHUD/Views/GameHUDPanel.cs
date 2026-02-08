using UISystem.Panels;
using UnityEngine.UIElements;

namespace UI.GameHUD.Views
{
    public class GameHUDPanel : Panel
    {
        private string _takeItemHintFormat;

        private Label _takeItemHintLabel;
        private VisualElement _hintContainer;
        
        protected override void ShowHandle()
        {
            _takeItemHintLabel = RootElement.Q<Label>(classes: "take-item-hint");
            _hintContainer = RootElement.Q<VisualElement>(classes: "hint-container");

            _takeItemHintFormat = _takeItemHintLabel.text;
        }

        public void ShowTakeItemHint(string button)
        {
            _hintContainer.visible = true;
            _takeItemHintLabel.text = string.Format(_takeItemHintFormat, button);
        }

        public void HideTakeItemHint()
        {
            _hintContainer.visible = false;
        }
    }
}