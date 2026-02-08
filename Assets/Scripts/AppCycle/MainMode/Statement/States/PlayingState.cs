using QCore.StateMachine.States;
using Services.Items.World.Spawning;
using UI.GameHUD.Views;
using UISystem.Services;
using Zenject;

namespace AppCycle.MainMode.Statement.States
{
    public class PlayingState : State
    {
        [Inject] private IUIPanelsService _panelsService;
        [Inject] private IPersistentWorldItemsSpawner _persistentWorldItemsSpawner;
        
        public override void Enter()
        {
            _panelsService.Open<GameHUDPanel>();
            _persistentWorldItemsSpawner.Spawn();
        }

        private void OpenUI()
        {
        }

        public override void Exit()
        {
        }
    }
}