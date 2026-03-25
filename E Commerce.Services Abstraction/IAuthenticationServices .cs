using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;

namespace E_Commerce.Services_Abstraction;

public interface IAuthenticationServices
{

    Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);
    Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);

    Task<bool> CheckEmailAsync(string email);

    Task<Result<UserDTO>> GetUserByEmailAsync(string email);

    Task<Result<string>> ForgotPasswordAndSendOtpAsync(ForgotPasswordDTO request);
    Task<Result<UserDTO>> ResetPasswordWithOtpAsync(ResetPasswordDTO request);

    Task<Result<AddressDTO>> GetCurrentUserAddressAsync(string email);
    Task<Result<AddressDTO>> UpdateCurrentUserAddressAsync(string email , AddressDTO addressDTO);

    Task<Result<bool>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);
    Task<Result<UserDTO>> LoginWithGoogleAsync(string googleToken);
  

}
