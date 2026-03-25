using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using OtpNet;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace E_Commerce.Services;

public class AuthenticationServices : IAuthenticationServices
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthenticationServices(UserManager<ApplicationUser> userManager ,
        IConfiguration configuration , IEmailService emailService , 
        IMapper mapper , IHttpContextAccessor httpContextAccessor ,
         IHttpClientFactory httpClientFactory
        )
    {
        _userManager = userManager;
        _configuration = configuration;
        _emailService = emailService;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<bool> CheckEmailAsync(string email)
    {
        var user =await _userManager.FindByEmailAsync(email);
        return user != null;
    }


    public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return Error.NotFound("User.NotFound" , $"User With Email :{email} Not Found ");

        return new UserDTO(user.Email!, user.DisplayName, await CreateTokenAsync(user));
    }

    public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
    {
        //get user by email
        var user = await _userManager.FindByEmailAsync(loginDTO.Email);
        if (user is null)
            return Error.InvalidCrendentials("User.InvalidCrendentials");
        //check the password 
        var isPasswordValid =await _userManager.CheckPasswordAsync(user ,loginDTO.Password);

        if (!isPasswordValid)
            return Error.InvalidCrendentials("User.InvalidCrendentials");

        var token = await CreateTokenAsync(user);
        return new UserDTO(loginDTO.Email , user.DisplayName , token);

    }

    public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
    {
        var user = new ApplicationUser()
        {
            Email = registerDTO.Email,
            DisplayName = registerDTO.DisplayName,
            PhoneNumber = registerDTO.PhoneNumber,
            UserName = registerDTO.UserName
        };

       var identityResult = await _userManager.CreateAsync(user , registerDTO.Password);
        if (identityResult.Succeeded)
        {
            var token = await CreateTokenAsync(user);
            return new UserDTO(user.Email , user.DisplayName , token);
        }

        return identityResult.Errors.Select(e => Error.Validation(e.Code,e.Description)).ToList();

    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        //user - issuer - audience ,signingCredentials , clamis

        var clamis = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Email , user.Email!),
            new Claim(JwtRegisteredClaimNames.Name , user.UserName!)
        };//add clamis

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            clamis.Add(new Claim(ClaimTypes.Role, role));//add role
        }

        var secretKey = _configuration["JWTOptions:SecretKey"]; // secret key 
        var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)); // encoding secretKey
        var Credentials = new SigningCredentials(Key ,SecurityAlgorithms.HmacSha256);//key & algorism

        var token = new JwtSecurityToken
            (
            issuer: _configuration["JWTOptions:issuer"],
            audience: _configuration["JWTOptions:audience"],
            expires: DateTime.Now.AddHours(1),
            signingCredentials: Credentials,
            claims : clamis

            );

        return new JwtSecurityTokenHandler().WriteToken(token); // to string 
    }


    public async Task<Result<string>> ForgotPasswordAndSendOtpAsync(ForgotPasswordDTO request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return "If email exists, OTP will be sent";

        //var otp = new Random().Next(100000, 999999).ToString();

        var secretKey = KeyGeneration.GenerateRandomKey(20);
        var secretKeyString = Base32Encoding.ToString(secretKey);
        var totp = new Totp(secretKey, step: 300);
        var otp = totp.ComputeTotp();
        var remainingSeconds = totp.RemainingSeconds();

        user.OtpCode = secretKeyString;
        user.OtpExpiry = DateTime.UtcNow.AddSeconds(remainingSeconds);
        await _userManager.UpdateAsync(user);

        await _emailService.SendOtpEmailAsync(user.Email!, otp);

        return "OTP sent to your email";
    }

    public async Task<Result<UserDTO>> ResetPasswordWithOtpAsync(ResetPasswordDTO request)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return Error.Validation("Password.Mismatch", "Passwords do not match");

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Error.NotFound("User.NotFound", "User not found");

        //if (user.OtpCode != request.OtpCode)
        //    return Error.Validation("Invalid.Otp", "Invalid OTP code");

        if (user.OtpExpiry < DateTime.UtcNow)
            return Error.Validation("Otp.Expired", "OTP code has expired");



        var secretKey = Base32Encoding.ToBytes(user.OtpCode);
        var totp = new Totp(secretKey, step: 300);
        bool isValid = totp.VerifyTotp(request.OtpCode, out long timeStepMatched,
          VerificationWindow.RfcSpecifiedNetworkDelay);
        if (!isValid)
            return Error.Validation("Invalid.Otp", "Invalid OTP code");

        user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, request.NewPassword);

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return updateResult.Errors
                .Select(e => Error.Validation(e.Code, e.Description))
                .ToList();
        }

        user.OtpCode = null;
        user.OtpExpiry = null;
        await _userManager.UpdateAsync(user);

        var jwtToken = await CreateTokenAsync(user);
        return new UserDTO(user.Email!, user.DisplayName, jwtToken);
    }

    public async Task<Result<AddressDTO>> GetCurrentUserAddressAsync(string email)
    {
        var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(e=>e.Email == email);
        if (user.Address is null )
            return Error.NotFound("User.NotFound", $"User With Email :{email} Not Found ");

        return _mapper.Map<AddressDTO>(user.Address);
    }

    public async Task<Result<AddressDTO>> UpdateCurrentUserAddressAsync(string email, AddressDTO addressDTO)
    {
        var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(e => e.Email == email);
        if (user.Address is not null)
        {
            user.Address.FirstName = addressDTO.FirstName;
            user.Address.LastName = addressDTO.LastName;
            user.Address.City = addressDTO.City;
            user.Address.Street = addressDTO.Street;
            user.Address.Country = addressDTO.Country;
        }
        else
        {
            user.Address = _mapper.Map<AddressDTO,Address>(addressDTO);
        }
           
        await _userManager.UpdateAsync(user);
        return _mapper.Map<AddressDTO>(user.Address);

    }

    public async Task<Result<UserDTO>> LoginWithGoogleAsync(string googleToken)
    {
        var settings = new GoogleJsonWebSignature.ValidationSettings()
        {
            Audience = new List<string> { _configuration["Authentication:Google:ClientId"] }
        };


        var payload = await GoogleJsonWebSignature.ValidateAsync(googleToken, settings);

        var user = await _userManager.FindByEmailAsync(payload.Email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                Email = payload.Email,
                UserName = payload.Email,
                DisplayName = payload.Name ?? payload.Email.Split('@')[0],
                EmailConfirmed = true  
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                var errors = createResult.Errors.Select(e =>
                    Error.Validation(e.Code, e.Description)).ToList();
                return errors;
            }
        }

        var token = await CreateTokenAsync(user);
        return new UserDTO(user.Email, user.DisplayName, token);
    }



    public async Task<Result<bool>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
    {
        var email = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Error.Unauthorized("User.Unauthorized" , "This Email Is Not Exsits");

        if (changePasswordDTO.NewPassword != changePasswordDTO.ConfirmPassword)
            return Error.Validation("Password.Mismatch", "Passwords do not match");


        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Error.NotFound("User.NotFound", "User Not Found");

        var result = await _userManager.ChangePasswordAsync(
           user,
           changePasswordDTO.CurrentPassword,
           changePasswordDTO.NewPassword
       );

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList();
            return errors;
        }
        return result.Succeeded;
    }
}
