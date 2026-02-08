using QCore.Tools.Providers;
using Services.Inventory.Configs;
using UI.Inventory.Views;
using UISystem.Services;
using UnityEngine.InputSystem;
using Zenject;

namespace Services.Inventory
{
    public class InventoryOpener
    {
        private InventoryConfig Config => _configProvider.Provide();
        
        [Inject] private IDataProvider<InventoryConfig> _configProvider;
        [Inject] private IUIPanelsService _panelsService;
        
        public void Init()
        {
            Config.OpenCloseInput.action.performed += InputPerformHandle;
        }

        private void InputPerformHandle(InputAction.CallbackContext context)
        {
            bool isOpen = _panelsService.TryGet<InventoryPanel>(out _);

            if (isOpen)
            {
                _panelsService.Close<InventoryPanel>();
            }
            else
            {
                _panelsService.Open<InventoryPanel>();
            }
        }

        public void Dispose()
        {
            Config.OpenCloseInput.action.performed -= InputPerformHandle;
        }
    }
}