using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.DROP.DataBroker.UI
{
    public class AppState
    {
        public DataBrokerUserDto? DataBrokerUser { get; set; }

        public DataBrokerSnapshotDto? DataBrokerSnapshot { get; set; }

        // You can raise events if you want to notify UI on change
        //public event Action? OnChange;
    }
}
