using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Repositories;

public class AppVersionRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, AppVersion>(dbContext), IAppVersionRepository;