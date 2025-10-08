using LogsManagment.Core.Common;
using LogsManagment.Core.Common.SchoolProject.Core.Basics;
using LogsManagment.Core.Features.Users.Commands.Models;
using LogsManagment.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LogsManagment.Core.Features.Users.Commands.Handlers
{
    public class LoginUserHandler : ResponseHandler, IRequestHandler<LoginUserCommandModel, Response<string>>
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;

        public LoginUserHandler(UserManager<AppUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        public async Task<Response<string>> Handle(LoginUserCommandModel request, CancellationToken cancellationToken)
        {
            // 🔹 Find user by username
            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return new Response<string>("Invalid username or password", false);

            // 🔹 Get roles
            var userRoles = await _userManager.GetRolesAsync(user);

            // 🔹 Claims for JWT
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? "Unknown"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            // 🔹 Add role claims
            authClaims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            // 🔹 Read settings
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKeyForJWTTokenGeneration2025ThisIsAVeryStrongSecretKeyForJWT!"));

            // 🔹 Generate JWT token
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
                claims: authClaims,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            string jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new Response<string>(jwt, true);
        }
    }
}
