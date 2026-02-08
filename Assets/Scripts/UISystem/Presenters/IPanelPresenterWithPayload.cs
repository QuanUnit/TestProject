namespace UISystem.Presenters
{
    public interface IPanelPresenterWithPayload<in T>
    {
        public void SetPayload(T payload);
    }
}