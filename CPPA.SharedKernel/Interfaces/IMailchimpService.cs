using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
      public interface IMailchimpService
    {
        Task<bool> AddSubscriberAsync(string email, string firstName, string lastName);
    }
}
