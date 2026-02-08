using UISystem.Panels;

namespace UISystem.Presenters
{
    public interface IPanelPresenter<in T> : IPanelPresenter where T : Panel
    {
        public void StartPresenting(T panel);
        public void StopPresenting(T panel);
    }

    public interface IPanelPresenter
    {
        public void StartPresenting(Panel panel);
        public void StopPresenting(Panel panel);
    }
}