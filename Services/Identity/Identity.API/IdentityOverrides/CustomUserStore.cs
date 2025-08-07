using Identity.Data.Relational;
using Identity.Data.Relational.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.API.IdentityOverrides;


public class CustomUserStore(ApplicationDbContext context, IdentityErrorDescriber describer = null)
    : UserStore<Account, Role, ApplicationDbContext, Guid>(context, describer)
{
    private readonly ApplicationDbContext _context = context;


    public override async Task<Account?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken = new())
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == normalizedUserName, cancellationToken: cancellationToken);
    }

    public override async Task<Account?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = new())
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken: cancellationToken);
    }
}