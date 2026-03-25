using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOs.IdentityDTOs;

public class ResetPasswordDTO
{
    public string Email { get; set; } = default!;
  

    public string NewPassword { get; set; } = default!;
    public string ConfirmPassword { get; set; } = default!;

    public string OtpCode { get; set; } = default!;
}
