using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.CustomExceptions;
using API.Data;
using API.Interfaces;
using API.models;
using API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace API.Services
{
    public class UserService(DataContext _repository, IPasswordHasher<User> _passwordHasher, IConfiguration _config) : IUserService
    {
        public async Task <User?> GetByUserName(string username)
        {
            var user = await _repository.Users.FirstOrDefaultAsync( u => u.UserName.ToLower() == username.ToLower());
            return user;
        }


        // REGISTER
        public async Task<User> Register(string username, string password)
        {
            var existingUser = await GetByUserName(username);
            if (existingUser != null)
            {
                throw new UserRegistrationsException("username must be unique");
            }

            var user = new User
            {
                UserName = username,
                Role = "user",
                Password = ""
            };

            user.Password = _passwordHasher.HashPassword(user, password);

            await _repository.Users.AddAsync(user);
            await _repository.SaveChangesAsync();

            return user;
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            var users = await _repository.Users.AsNoTracking().ToListAsync();
            
            return users;
        }


        // LOGIN
        public async Task<string> Login (string username, string password)
        {
            var user = await GetByUserName(username);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, password);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                throw new NotFoundException("User not found");
            }

            var tokenKey = _config["TokenKey"];
            if (tokenKey == null)
            {
                throw new Exception("Token Key not set");
            }

            if (tokenKey.Length < 65)
            {
                throw new Exception("Invalid Token Key, must be at least 65 charachters in lenght");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var _token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddDays(7), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(_token);

        }

        // DELETE
        public async Task Delete(int id)
        {
            var user = await _repository.Users.FindAsync(id);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            _repository.Users.Remove(user);
            await _repository.SaveChangesAsync();
        }
                
    }
}