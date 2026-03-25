using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers;

public class AuthenticationController : ApiBaseController
{
    private readonly IAuthenticationServices _authenticationService;

    public AuthenticationController(IAuthenticationServices authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
    {
        var result = await _authenticationService.LoginAsync(loginDTO);
        return HandleReslut(result);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
    {
        var result = await _authenticationService.RegisterAsync(registerDTO);
        return HandleReslut(result);
    }


    [HttpGet("emailExists")]

    public async Task<ActionResult<bool>> CheckEmail(string email)
    {
        var result = await _authenticationService.CheckEmailAsync(email);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("currentUser")]
    public async Task<ActionResult<UserDTO>> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)!;
        var result = await _authenticationService.GetUserByEmailAsync(email);

        return HandleReslut(result);
    }


    [HttpPost("forgot-password")]
    public async Task<ActionResult<string>> ForgotPassword(ForgotPasswordDTO forgotPasswordDTO)
    {
        var result = await _authenticationService.ForgotPasswordAndSendOtpAsync(forgotPasswordDTO);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

  

    [HttpPost("reset-password")]
    public async Task<ActionResult<UserDTO>> ResetPasswordWithOtp(ResetPasswordDTO request)
    {
        var result = await _authenticationService.ResetPasswordWithOtpAsync(request);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }


    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<bool>> ChangePassword(ChangePasswordDTO changePasswordDTO)
    {
        var result = await _authenticationService.ChangePasswordAsync(changePasswordDTO);
        return HandleReslut(result);
    }

    [HttpPost("login/google")]
    public async Task<ActionResult<UserDTO>> LoginWithGoogle(GoogleLoginDTO googleLoginDTO)
    {
        var result = await _authenticationService.LoginWithGoogleAsync(googleLoginDTO.Token);
        return HandleReslut(result);
    }

    [Authorize]
    [HttpGet("GetCurrentUserAddress")]
    public async Task<ActionResult<AddressDTO>> GetCurrentUserAddress()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);

        var result = await _authenticationService.GetCurrentUserAddressAsync(email!);

        return Ok(result);
    }


    [Authorize]
    [HttpPut("UpdateCurrentUserAddress")]

    public async Task<ActionResult<AddressDTO>> UpdateCurrentUserAddress(AddressDTO addressDTO)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);

        var result = await _authenticationService.UpdateCurrentUserAddressAsync(email, addressDTO);
        return Ok(result);

    }
}
