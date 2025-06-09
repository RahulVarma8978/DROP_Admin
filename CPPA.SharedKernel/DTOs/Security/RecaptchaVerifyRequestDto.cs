using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Security
{
    public class RecaptchaVerifyRequestDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
