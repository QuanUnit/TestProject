using Entities.Player;
using Entities.Player.Interaction;
using Extensions;
using QCore.Tools.Providers;
using UI.GameHUD.Views;
using UISystem.Presenters;
using Zenject;

namespace UI.GameHUD.Presenters
{
    public class GameHUDPanelPresenter : PanelPresenter<GameHUDPanel>
    {
        [Inject] private IDataProvider<Player> _playerProvider;

        private ItemsSensor _itemsSensor;
        private ItemsCollector _itemsCollector;

        protected override void StartPresentingInternal()
        {
            Player player = _playerProvider.Provide();
            
            _itemsSensor =  player.GetComponent<ItemsSensor>();
            _itemsCollector =  player.GetComponent<ItemsCollector>();
            
            _itemsSensor.ItemsInAreaCountChanged += ItemsInAreaCountChangeHandle;

            ItemsInAreaCountChangeHandle(_itemsSensor.ItemsInArea.Count);
        }

        private void ItemsInAreaCountChangeHandle(int count)
        {
            bool canCollect = _itemsCollector.CanCollectAnyItem();
            
            if (canCollect)
            {
                string button = _itemsCollector.CollectInputAction.GetButtonDisplayName();
                Panel.ShowTakeItemHint(button);
            }
            else
            {
                Panel.HideTakeItemHint();
            }
        }

        protected override void StopPresentingInternal()
        {
            _itemsSensor.ItemsInAreaCountChanged -= ItemsInAreaCountChangeHandle;
        }
    }
}