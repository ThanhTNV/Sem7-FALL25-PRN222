using Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Authentication.Commands.Register
{
    public class RegisterCommandHandler(UserManager<IdentityUser> userManager, IUnitOfWork uoW) : IRequestHandler<RegisterCommand>
    {
        public async Task Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new IdentityUser
            {
                Email = request.Email,
                UserName = request.UserName ?? request.Email,
            };
            var IsEmailTaken = await userManager.FindByEmailAsync(request.Email);
            if (IsEmailTaken != null)
            {
                throw new Exception("Email is already taken");
            }
            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));
            }
            var domainUser = new Domain.Entities.User
            {
                IdentityUserId = user.Id,
                Email = user.Email,
            };

            await uoW.Repository<Domain.Entities.User>().AddAsync(domainUser);
            try
            {
                await uoW.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                // Rollback Identity user creation if domain user creation fails
                await userManager.DeleteAsync(user);
                throw new Exception("Registration failed. Please try again.", ex);
            }
        }
    }
}
