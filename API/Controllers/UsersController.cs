using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders.Physical;
using Microsoft.IdentityModel.Protocols;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UsersController(IUserService _userService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _userService.GetAll();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Role = user.Role
                });
            }

            return Ok(userDtos);
        }

        // REGISTER
        [HttpPost("register")]
    
        public async Task<ActionResult<RegisterRes>> Register(RegisterReq requestData)
        {
            try
            {
                var user = await _userService.Register(requestData.UserName, requestData.Password);
                return new RegisterRes
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Role = user.Role
                };
            }

            catch (UserRegistrationsException e)
            {
                return Conflict(new { title = "Error creating user", detail = e.Message});
            }

            catch (Exception)
            {
                return Problem(
                    title: "Error creating user",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<ActionResult<LoginRes>> Login (LoginReq requestData)
        {
            try
            {
                var token = await _userService.Login(requestData.UserName, requestData.Password);

                return new LoginRes { Token = token };
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "User not found", detail = e.Message});
            }
        }

    }
}