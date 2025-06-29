using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.Azure.Functions.Services.Interface
{
    public interface IScheduleNotificationService
    {
        Task SendFifteenDayReminderAsync();
        Task SendOneDayReminderAsync();
        Task SendLateRegistrationNoticeAsync();
    }
}
