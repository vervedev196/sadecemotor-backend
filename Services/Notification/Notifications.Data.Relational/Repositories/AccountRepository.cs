using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class AccountRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Account>(dbContext), IAccountRepository
{
}