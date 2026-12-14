using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using API.models;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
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

         // DELETE api/users/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {

                await _userService.Delete(id);

                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new {title = "User not found", detail = e.Message });
            }

            catch (InvalidException e)
            {
                return Conflict(new {title = "Cannot delete user", detail = e.Message });
            }

            catch(Exception e)
            {
                return Problem(detail: e.Message, statusCode: StatusCodes.Status500InternalServerError);
            }

        }

    }
}