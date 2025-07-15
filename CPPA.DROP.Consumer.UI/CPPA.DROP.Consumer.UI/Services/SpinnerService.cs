namespace CPPA.DROP.Consumer.UI.Services
{
    public class SpinnerService
    {
        public event Action OnShow;
        public event Action OnHide;

        public void Show() => OnShow?.Invoke();
        public void Hide() => OnHide?.Invoke();
    }
}