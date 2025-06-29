using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class UserGroupInfoDto
    {
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string CreationType { get; set; }
        public string Email { get; set; }
        public List<GroupInfoDto> Groups { get; set; } = new();
    }

    public class GroupInfoDto

    {
        public string GroupId { get; set; }
        public string DisplayName { get; set; }
    }
}
