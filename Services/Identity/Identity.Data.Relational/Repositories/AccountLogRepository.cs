using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Repositories;

public class AccountLogRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, AccountLog>(dbContext), IAccountLogRepository;