using System;
using UISystem.Panels;

namespace UISystem.Services
{
    public interface IUIPanelsService
    {
        public void Init();
        public PanelAndPresenterData<T> Open<T>(string rootName = null) where T : Panel;
        public PanelAndPresenterData<T> Open<T>(Func<T> panelGetter) where T : Panel;
        public PanelAndPresenterData Open(Type panelType, string rootName = null);
        public PanelAndPresenterData Open(Func<Panel> panelGetter);
        
        public PanelAndPresenterData<TPanel> OpenWithPayload<TPanel, TPayload>(TPayload payload, string rootName = null) where TPanel : Panel;
        public PanelAndPresenterData<TPanel> OpenWithPayload<TPanel, TPayload>(Func<TPanel> panelGetter, TPayload payload) where TPanel : Panel;
        public PanelAndPresenterData OpenWithPayload<TPayload>(Type panelType, TPayload payload, string rootName = null);
        public PanelAndPresenterData OpenWithPayload<TPayload>(Func<Panel> panelGetter, TPayload payload);
        
        public PanelAndPresenterData<T> Get<T>() where T : Panel;
        public PanelAndPresenterData Get(Type panelType);
        public bool TryGet<T>(out PanelAndPresenterData<T> found) where T : Panel;
        public bool TryGet(Type panelType, out PanelAndPresenterData found);
        public PanelAndPresenterData GetOrOpen(Type panelType, string rootName = null);
        public PanelAndPresenterData<T> GetOrOpen<T>(string rootName = null) where T : Panel;
        public void Close<T>() where T : Panel;
        public void Close(Type type);
        public void CloseAll();
    }
}