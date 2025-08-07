using Microsoft.AspNetCore.Components;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class PageTitleService
    {
        public event Action<string>? OnPageTitleChanged;

        public void SetPageTitle(string title)
        {
            OnPageTitleChanged?.Invoke(title);
        }
    }
}