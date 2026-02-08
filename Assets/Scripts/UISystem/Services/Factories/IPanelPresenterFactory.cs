using UISystem.Panels;
using UISystem.Presenters;

namespace UISystem.Services.Factories
{
    public interface IPanelPresenterFactory
    {
        public IPanelPresenter<T> Create<T>(T panel) where T : Panel;
        public IPanelPresenter Create(Panel panel);
    }
}