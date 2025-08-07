using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Repositories;

public class PackageRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Package>(dbContext), IPackageRepository;