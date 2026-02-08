using Camera;
using Entities.Player;
using Entities.Player.Interaction;
using Entities.Player.Movement;
using QCore.Tools.Providers;
using Zenject;

namespace Services
{
    public class ControlsService : IControlsService
    {
        private Player Player => _playerProvider.Provide();
        
        [Inject] private IDataProvider<Player> _playerProvider;
        
        public void TogglePlayerControls(bool value)
        {
            Player.GetComponent<MovementInput>().enabled = value;
            Player.GetComponent<ThirdPersonCameraInput>().enabled = value;
            Player.GetComponent<ItemsCollector>().enabled = value;
        }
    }
}