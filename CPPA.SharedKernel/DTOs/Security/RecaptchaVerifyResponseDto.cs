using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Security
{
    public class RecaptchaVerifyResponseDto
    {
        public bool Success { get; set; }
        public float Score { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTime ChallengeTs { get; set; }
        public string Hostname { get; set; } = string.Empty;
        public List<string> ErrorCodes { get; set; } = new();
    }
}
