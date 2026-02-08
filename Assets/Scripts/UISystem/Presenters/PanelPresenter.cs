using UISystem.Panels;

namespace UISystem.Presenters
{
    public abstract class PanelPresenter<T> : IPanelPresenter<T> where T : Panel
    {
        protected T Panel { get; private set; }
        
        public void StartPresenting(Panel panel)
        {
            Panel = (T)panel;
            StartPresentingInternal();
        }

        public void StopPresenting(Panel panel)
        {
            StopPresentingInternal();
            Panel = null;
        }
        
        public void StartPresenting(T panel)
        {
            Panel = panel;
            StartPresentingInternal();
        }

        public void StopPresenting(T panel)
        {
            StopPresentingInternal();
            Panel = null;
        }

        protected virtual void StartPresentingInternal() {}
        protected virtual void StopPresentingInternal() {}
    }
}