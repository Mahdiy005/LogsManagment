using LogsManagment.Core.Common;
using LogsManagment.Core.Common.SchoolProject.Core.Basics;
using LogsManagment.Core.Enums;
using LogsManagment.Core.Features.Users.Commands.Models;
using LogsManagment.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace LogsManagment.Core.Features.Users.Commands.Handlers
{
    public class AddUserHandler : ResponseHandler, IRequestHandler<AddUserCommandModel, Response<string>>
    {
        private readonly UserManager<AppUser> userManager;

        public AddUserHandler(UserManager<AppUser> _userManager)
        {
            userManager = _userManager;
        }
        public async Task<Response<string>> Handle(AddUserCommandModel request, CancellationToken cancellationToken)
        {
            // Store the user in the database (this is just a placeholder logic)
            var user = new AppUser
            {
                UserName = request.Name,
                Email = request.Email
            };

            var res = await userManager.CreateAsync(user, request.Password);
            if (res.Succeeded)
            {
                // assign role as regular
                userManager.AddToRoleAsync(user, Roles.User).Wait();
                return Success("User added successfully");
            }
            else
            {
                var errors = string.Join(", ", res.Errors.Select(e => e.Description));
                return BadRequest<string>(errors);
            }
        }
    }
}
