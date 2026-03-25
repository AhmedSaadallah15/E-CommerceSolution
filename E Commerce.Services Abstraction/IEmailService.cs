using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IEmailService
    {

        Task SendOtpEmailAsync(string email, string otp);


    }
}
