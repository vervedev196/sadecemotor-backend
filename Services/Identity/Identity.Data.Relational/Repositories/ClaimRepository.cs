using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Repositories
{
    public class ClaimRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Claim>(dbContext), IClaimRepository;
}
