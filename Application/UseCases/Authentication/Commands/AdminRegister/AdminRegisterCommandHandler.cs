using Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Authentication.Commands.AdminRegister
{
    public class AdminRegisterCommandHandler(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IUnitOfWork uoW) : IRequestHandler<AdminRegisterCommand>
    {
        public async Task Handle(AdminRegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new IdentityUser
            {
                Email = request.Email,
                UserName = request.UserName ?? request.Email,
            };
            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            // Ensure the Admin role exists
            var adminRoleExists = await roleManager.RoleExistsAsync("Admin");
            if (!adminRoleExists)
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole("Admin"));
                if (!roleResult.Succeeded)
                {
                    throw new Exception(string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }
            // Assign the Admin role to the user
            var addToRoleResult = await userManager.AddToRoleAsync(user, "Admin");
            if (!addToRoleResult.Succeeded)
            {
                throw new Exception(string.Join(", ", addToRoleResult.Errors.Select(e => e.Description)));
            }
            var domainUser = new Domain.Entities.User
            {
                IdentityUserId = user.Id,
                Email = user.Email,
            };
            await uoW.Repository<Domain.Entities.User>().AddAsync(domainUser);
            await uoW.SaveChangesAsync(cancellationToken);
        }
    }
}
