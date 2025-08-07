using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Repositories;

public class CompanyRepository(ApplicationDbContext dbContext) :
    GenericRepository<ApplicationDbContext, Company>(dbContext), ICompanyRepository;
