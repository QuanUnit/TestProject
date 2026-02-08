using System;
using System.Collections.Generic;
using System.Linq;
using UISystem.Panels;
using UISystem.Presenters;
using UISystem.Services.Factories;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UISystem.Services
{
    public class UIPanelsService : IUIPanelsService
    {
        private readonly IPanelFactory _panelFactory;
        private readonly IPanelPresenterFactory _presenterFactory;
        
        private readonly Dictionary<Type, PanelAndPresenterData> _openedPanels = new();
        private readonly Dictionary<string, Transform> _groupsRoots = new Dictionary<string, Transform>();
        
        private const string UIGlobalRootName = "UI";
        private const string GenericGroupName = "Generic";
        private const string GroupNamePrefix = "Group_";
        
        private Transform _uiGlobalRoot;

        public UIPanelsService(IPanelFactory panelFactory, IPanelPresenterFactory presenterFactory)
        {
            _panelFactory = panelFactory;
            _presenterFactory = presenterFactory;
        }
        
        public void Init()
        {
            _uiGlobalRoot = CreateUIGlobalRoot();
        }
        
        public PanelAndPresenterData<T> Open<T>(string rootName = null) where T : Panel
        {
            PanelAndPresenterData data = Open(typeof(T), rootName);

            return data.CastToGeneric<T>();
        }

        public PanelAndPresenterData<T> Open<T>(Func<T> panelGetter) where T : Panel
        {
            PanelAndPresenterData data = Open((Func<Panel>)panelGetter);

            return data.CastToGeneric<T>();
        }

        public PanelAndPresenterData Open(Type panelType, string rootName = null)
        {
            return OpenInternal<object>(panelType, rootName);
        }

        public PanelAndPresenterData Open(Func<Panel> panelGetter)
        {
            return OpenInternal<object>(panelGetter);
        }

        private PanelAndPresenterData OpenInternal<TPayload>(Func<Panel> panelGetter, TPayload payload = default)
        {
            Panel panel = panelGetter.Invoke();
            Type panelType = panel.GetType();
            
            if (_openedPanels.TryGetValue(panelType, out PanelAndPresenterData data))
            {
                panel = data.Panel;
                panel.Show();
                return data;
            }
            
            if (panel is IPanelWithPayload<TPayload> panelWithPayload)
            {
                panelWithPayload.SetPayload(payload);
            }
            
            IPanelPresenter presenter = _presenterFactory.Create(panel);
            
            if (presenter is IPanelPresenterWithPayload<TPayload> presenterWithPayload)
            {
                presenterWithPayload.SetPayload(payload);
            }
            
            panel.Show();
            presenter.StartPresenting(panel);

            PanelAndPresenterData panelAndPresenterData = new PanelAndPresenterData(panel, presenter);
            _openedPanels.Add(panelType, panelAndPresenterData);

            return panelAndPresenterData;
        }

        private PanelAndPresenterData OpenInternal<TPayload>(Type panelType, string rootName = null, TPayload payload = default)
        {
            Panel panel = default;
            
            if (_openedPanels.TryGetValue(panelType, out PanelAndPresenterData data))
            {
                panel = data.Panel;
                panel.Show();
                return data;
            }
            
            Transform root = ResolveOrCreateRoot(rootName);
            panel = _panelFactory.Create(panelType, root);
            
            if (panel is IPanelWithPayload<TPayload> panelWithPayload)
            {
                panelWithPayload.SetPayload(payload);
            }
            
            IPanelPresenter presenter = _presenterFactory.Create(panel);
            
            if (presenter is IPanelPresenterWithPayload<TPayload> presenterWithPayload)
            {
                presenterWithPayload.SetPayload(payload);
            }
            
            panel.Show();
            presenter.StartPresenting(panel);
            PanelAndPresenterData panelAndPresenterData = new PanelAndPresenterData(panel, presenter);
            _openedPanels.Add(panelType, panelAndPresenterData);

            return panelAndPresenterData;
        }

        public PanelAndPresenterData<TPanel> OpenWithPayload<TPanel, TPayload>(TPayload payload, string rootName = null) where TPanel : Panel
        {
            PanelAndPresenterData panelAndPresenterData = OpenInternal(typeof(TPanel), rootName, payload);

            return panelAndPresenterData.CastToGeneric<TPanel>();
        }

        public PanelAndPresenterData<TPanel> OpenWithPayload<TPanel, TPayload>(Func<TPanel> panelGetter, TPayload payload) where TPanel : Panel
        {
            PanelAndPresenterData panelAndPresenterData = OpenInternal(panelGetter, payload);

            return panelAndPresenterData.CastToGeneric<TPanel>();
        }

        public PanelAndPresenterData OpenWithPayload<TPayload>(Type panelType, TPayload payload, string rootName = null)
        {
            PanelAndPresenterData panelAndPresenterData = OpenInternal(panelType, rootName, payload);

            return panelAndPresenterData;
        }

        public PanelAndPresenterData OpenWithPayload<TPayload>(Func<Panel> panelGetter, TPayload payload)
        {
            PanelAndPresenterData panelAndPresenterData = OpenInternal(panelGetter, payload);

            return panelAndPresenterData;
        }

        public PanelAndPresenterData<T> Get<T>() where T : Panel
        {
            Type type = typeof(Panel);
            PanelAndPresenterData data = Get(type);

            return data.CastToGeneric<T>();
        }

        public PanelAndPresenterData Get(Type panelType)
        {
            PanelAndPresenterData data = _openedPanels[panelType];
            return data;
        }

        public bool TryGet<T>(out PanelAndPresenterData<T> found) where T : Panel
        {
            found = default;
            
            bool isFound = TryGet(typeof(T), out PanelAndPresenterData foundData);

            if (isFound == false) return false;

            found = foundData.CastToGeneric<T>();
            return true;
        }

        public bool TryGet(Type panelType, out PanelAndPresenterData found)
        {
            found = default;

            if (_openedPanels.TryGetValue(panelType, out found) == false)
            {
                return false;
            }

            return true;
        }

        public PanelAndPresenterData GetOrOpen(Type panelType, string rootName = null)
        {
            if (TryGet(panelType, out PanelAndPresenterData data))
            {
                return data;
            }

            return Open(panelType, rootName);
        }

        public PanelAndPresenterData<T> GetOrOpen<T>(string rootName = null) where T : Panel
        {
            if (TryGet(out PanelAndPresenterData<T> data))
            {
                return data;
            }

            return Open<T>(rootName);
        }

        public void Close<T>() where T : Panel
        {
            Close(typeof(T));
        }

        public async void Close(Type type)
        {
            if (_openedPanels.ContainsKey(type) == false)
            {
                return;
            }
            
            PanelAndPresenterData panelAndPresenter = _openedPanels[type];
            Panel panel = panelAndPresenter.Panel;
            IPanelPresenter presenter = panelAndPresenter.Presenter;
            
            panel.Hide();
            
            presenter.StopPresenting(panel);
            _openedPanels.Remove(type);
            
            Object.Destroy(panel.gameObject);
        }

        public void CloseAll()
        {
            List<Type> panelsForClosing = GetOpenedPanelsTypesNotInClosingProcess();

            foreach (var panelType in panelsForClosing)
            {
                Close(panelType);
            }
        }

        private List<Type> GetOpenedPanelsTypesNotInClosingProcess()
        {
            List<Type> result = _openedPanels.Select(a => a.Key).ToList();

            return result;
        }

        private Transform CreateUIGlobalRoot()
        {
            Transform root = new GameObject(UIGlobalRootName).transform;
            Object.DontDestroyOnLoad(root);
            return root;
        }

        private Transform CreateGroupRoot(string nameRoot, Transform globalUIRoot = null)
        {
            if (globalUIRoot == null)
            {
                globalUIRoot = _uiGlobalRoot;
            }

            string name = GroupNamePrefix + nameRoot;
            Transform root = new GameObject(name, typeof(CanvasGroup)).transform;
            root.SetParent(globalUIRoot);
            return root;
        }

        private Transform ResolveOrCreateRoot(string rootName)
        {
            if (rootName == null)
            {
                rootName = GenericGroupName;
            }

            if (_groupsRoots.ContainsKey(rootName))
            {
                return _groupsRoots[rootName];
            }

            Transform newRoot = CreateGroupRoot(rootName);
            _groupsRoots.Add(rootName, newRoot);
            return newRoot;
        }
    }
}