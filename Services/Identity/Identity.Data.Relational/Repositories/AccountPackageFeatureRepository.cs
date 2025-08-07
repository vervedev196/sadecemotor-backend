using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Repositories;

public class AccountPackageFeatureRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, AccountPackageFeature>(dbContext), IAccountPackageFeatureRepository;