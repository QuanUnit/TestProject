using System;
using System.Collections.Generic;
using UI.GameHUD.Presenters;
using UI.GameHUD.Views;
using UI.Inventory.Presenters;
using UI.Inventory.Views;
using UISystem.Panels;
using UISystem.Presenters;
using Zenject;

namespace UISystem.Services.Factories
{
    public class PanelPresenterFactory : IPanelPresenterFactory
    {
        [Inject] private DiContainer _container;

        private readonly Dictionary<Type, Type> _panelTypeToPresenterType = new Dictionary<Type, Type>()
        {
            { typeof(GameHUDPanel), typeof(GameHUDPanelPresenter) },
            { typeof(InventoryPanel), typeof(InventoryPanelPresenter) },
        };
        
        public IPanelPresenter<T> Create<T>(T panel) where T : Panel
        {
            return (IPanelPresenter<T>)Create((Panel)panel);
        }

        public IPanelPresenter Create(Panel panel)
        {
            Type panelType = panel.GetType();
            IPanelPresenter presenter = CreateInternal(panelType);
            return presenter;
        }

        private IPanelPresenter CreateInternal(Type panelType)
        {
            Type presenterType = _panelTypeToPresenterType[panelType];

            return (IPanelPresenter)_container.Instantiate(presenterType);
        }
    }
}