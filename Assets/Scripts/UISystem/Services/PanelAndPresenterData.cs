using UISystem.Panels;
using UISystem.Presenters;

namespace UISystem.Services
{
    public struct PanelAndPresenterData<T> where T : Panel
    {
        public T Panel;
        public IPanelPresenter<T> Presenter;

        public PanelAndPresenterData(T panel, IPanelPresenter<T> presenter)
        {
            Panel = panel;
            Presenter = presenter;
        }
    }
    
    public struct PanelAndPresenterData
    {
        public Panel Panel;
        public IPanelPresenter Presenter;

        public PanelAndPresenterData(Panel panel, IPanelPresenter presenter)
        {
            Panel = panel;
            Presenter = presenter;
        }

        public PanelAndPresenterData<T> CastToGeneric<T>() where T : Panel
        {
            return new PanelAndPresenterData<T>((T)Panel, (IPanelPresenter<T>)Presenter);
        }
    }
}