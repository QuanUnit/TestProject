namespace UISystem.Panels
{
    public interface IPanelWithPayload<in T>
    {
        public void SetPayload(T payload);
    }
}