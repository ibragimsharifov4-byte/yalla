using Application.DTOs;
using Infrastructure.Services;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<AppUser> user , TokenService tokenService) : ControllerBase
{
    private readonly UserManager<AppUser> _userManager = user;
    private readonly TokenService _tokenService = tokenService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new AppUser
        {
            Fullname = dto.Fullname,
            UserName = dto.UserName,
            Email = dto.Email
        };

        var newUser = await _userManager.CreateAsync(user , dto.Password!);

        if(!newUser.Succeeded)
        {
            return BadRequest("Поля заполнения обязательны");
        }

        await _userManager.AddToRoleAsync(user , "User");

        return Ok("Пользователь успешно зарегестрирован");
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var findUser = await _userManager.FindByNameAsync(dto.UserName!);

        if(findUser == null)
        {
            return Unauthorized("Пользователь не найден");
        }

        var checking = await _userManager.CheckPasswordAsync(findUser , dto.Password!);

        if(!checking)
        {
            return Unauthorized("Неправильный Username или Password");
        }

        var roles = await _userManager.GetRolesAsync(findUser);

        var token = _tokenService.GenerateToken(findUser, roles);

        return Ok(token);
    }

    [HttpPost("Forgot-Password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var finding = await _userManager.FindByEmailAsync(dto.Email!);
        if(finding == null)
        {
            return Ok("Новый пароль отправлен");
        }

        var getToken = await _userManager.GeneratePasswordResetTokenAsync(finding);

        return Ok(getToken);
    }

    [HttpPost("reset-Password")]
    public async Task<IActionResult> ResetPassword(ResetDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email!);

        if(user == null)
        {
            return BadRequest("Пользователь не найден");
        }

        var newUser = await _userManager.ResetPasswordAsync(user , dto.Token! , dto.newPassword!);

        if(!newUser.Succeeded)
            return BadRequest(newUser.Errors);

        return Ok("Пароль успешно изменён");
    }
}
