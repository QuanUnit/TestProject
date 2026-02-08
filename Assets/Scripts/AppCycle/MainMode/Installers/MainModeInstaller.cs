using System;
using AppCycle.MainMode.Statement;
using AppCycle.MainMode.Statement.States;
using Entities.Player;
using Environment;
using QCore.Tools.Providers;
using Services;
using Services.Inventory;
using Services.Inventory.Configs;
using Services.Items;
using Services.Items.DataSource;
using Services.Items.DataSource.Configs;
using Services.Items.World.Configs;
using Services.Items.World.Spawning;
using Services.Pointer;
using UISystem.Services;
using UISystem.Services.Factories;
using UISystem.Services.PanelsSources;
using UISystem.Services.PanelsSources.Configs;
using UnityEngine;
using Zenject;

namespace AppCycle.MainMode.Installers
{
    public class MainModeInstaller : MonoInstaller
    {
        [Header("References")] 
        [SerializeField] private Player _player;
        [SerializeField] private SquareArea _itemsSpawnArea;
        
        [Header("Configs")]
        [SerializeField] private PersistentPanelsPrefabsSourceConfig _panelsPrefabsSourceConfig;
        [SerializeField] private WorldItemConfig _worldItemConfig;
        [SerializeField] private PersistentWorldItemsSpawnerConfig _persistentWorldItemsSpawnerConfig;
        [SerializeField] private FromJsonItemsDataSourceConfig _fromJsonItemsDataSourceConfig;
        [SerializeField] private InventoryConfig _inventoryConfig;
        [SerializeField] private DroppedItemsSpawnerConfig _droppedItemsSpawnerConfig;
        
        public override void InstallBindings()
        {
            BindPointerEnvironment();
            BindItemsEnvironment();
            BindUIEnvironment();
            BindInventoryEnvironment();
            BindPlayerEnvironment();
            
            BindStateMachine();
        }

        private void BindStateMachine()
        {
            MainModeStateMachine stateMachine = new MainModeStateMachine();
            
            stateMachine.AddState(Container.Instantiate<BootstrappingState>());
            stateMachine.AddState(Container.Instantiate<LoadingLocationState>());
            stateMachine.AddState(Container.Instantiate<PlayingState>());

            Container.BindInstance(stateMachine);
        }

        private void BindPointerEnvironment()
        {
            Container.Bind<IPointerService>().To<PointerService>().AsSingle();
        }

        private void BindItemsEnvironment()
        {
            DefaultDataProvider<SquareArea> itemsSpawnAreaProvider =
                new DefaultDataProvider<SquareArea>(_itemsSpawnArea);
            Container.Bind<IDataProvider<SquareArea>>().FromInstance(itemsSpawnAreaProvider).AsSingle();
            
            DefaultDataProvider<WorldItemConfig> worldItemConfigProvider =
                new DefaultDataProvider<WorldItemConfig>(_worldItemConfig);
            Container.Bind<IDataProvider<WorldItemConfig>>().FromInstance(worldItemConfigProvider).AsSingle();
            
            DefaultDataProvider<FromJsonItemsDataSourceConfig> fromJsonItemsDataSourceConfigProvider =
                new DefaultDataProvider<FromJsonItemsDataSourceConfig>(_fromJsonItemsDataSourceConfig);
            Container.Bind<IDataProvider<FromJsonItemsDataSourceConfig>>().FromInstance(fromJsonItemsDataSourceConfigProvider).AsSingle();

            DefaultDataProvider<PersistentWorldItemsSpawnerConfig> persistentWorldItemsSpawnerConfigProvider =
                new DefaultDataProvider<PersistentWorldItemsSpawnerConfig>(_persistentWorldItemsSpawnerConfig);
            Container.Bind<IDataProvider<PersistentWorldItemsSpawnerConfig>>().FromInstance(persistentWorldItemsSpawnerConfigProvider).AsSingle();
            
            DefaultDataProvider<DroppedItemsSpawnerConfig> droppedItemsSpawnerConfigProvider =
                new DefaultDataProvider<DroppedItemsSpawnerConfig>(_droppedItemsSpawnerConfig);
            Container.Bind<IDataProvider<DroppedItemsSpawnerConfig>>().FromInstance(droppedItemsSpawnerConfigProvider).AsSingle();
            
            Container.Bind<IWorldItemFactory>().To<WorldItemFactory>().AsSingle();
            Container.Bind<IItemsDataStorage>().To<ItemsDataStorage>().AsSingle();
            Container.Bind<IItemsDataSource>().To<FromJsonItemsDataSource>().AsSingle();
            Container.Bind<IPersistentWorldItemsSpawner>().To<PersistentWorldItemsSpawner>().AsSingle();
            Container.Bind<IDroppedItemsSpawner>().To<DroppedItemsSpawner>().AsSingle();
        }

        private void BindUIEnvironment()
        {
            Container.Bind<IPanelPresenterFactory>().To<PanelPresenterFactory>().AsSingle();
            Container.Bind<IPanelFactory>().To<PanelFactory>().AsSingle();
            Container.Bind<IUIPanelsService>().To<UIPanelsService>().AsSingle();
            Container.Bind<IPanelsPrefabsSource>().To<PersistentPanelsPrefabsSource>().AsSingle().WithArguments(_panelsPrefabsSourceConfig);
        }

        private void BindPlayerEnvironment()
        {
            Container.Bind<IControlsService>().To<ControlsService>().AsSingle();
            
            DefaultDataProvider<Player> playerProvider =
                new DefaultDataProvider<Player>(_player);
            Container.Bind<IDataProvider<Player>>().FromInstance(playerProvider).AsSingle();
        }

        private void BindInventoryEnvironment()
        {
            DefaultDataProvider<InventoryConfig> inventoryConfigProvider =
                new DefaultDataProvider<InventoryConfig>(_inventoryConfig);
            Container.Bind<IDataProvider<InventoryConfig>>().FromInstance(inventoryConfigProvider).AsSingle();
            
            Container.Bind<InventoryOpener>().AsSingle();
            Container.Bind<IInventory>().To<Inventory>().AsSingle();
        }
    }
}