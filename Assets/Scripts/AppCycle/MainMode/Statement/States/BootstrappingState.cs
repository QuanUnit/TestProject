using QCore.StateMachine.States;
using Services.Inventory;
using Services.Items;
using Services.Items.DataSource;
using Services.Pointer;
using UISystem.Services;
using UnityEngine;
using Zenject;

namespace AppCycle.MainMode.Statement.States
{
    public class BootstrappingState : State
    {
        [Inject] private IPointerService _pointerService;
        [Inject] private IUIPanelsService _panelsService;
        [Inject] private IItemsDataStorage _itemsDataStorage;
        [Inject] private IInventory _inventory;
        [Inject] private InventoryOpener _inventoryOpener;
        
        public override void Enter()
        {
            InitService();
            SetupPointer();
            
            StateMachine.EnterState<LoadingLocationState>();
        }

        private void InitService()
        {
            _panelsService.Init();
            _itemsDataStorage.Init();
            _inventoryOpener.Init();
            _inventory.Init();
        }

        private void SetupPointer()
        {
            _pointerService.ChangePointerVisible(false);
        }
    }
}