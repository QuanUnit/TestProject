using QCore.StateMachine.States;
using Services.Inventory;
using Zenject;

namespace AppCycle.MainMode.Statement.States
{
    public class CleaningState : State
    {
        [Inject] private InventoryOpener _inventoryOpener;
        
        public override void Enter()
        {
            DisposeServices();
        }

        private void DisposeServices()
        {
            _inventoryOpener.Dispose();
        }
    }
}