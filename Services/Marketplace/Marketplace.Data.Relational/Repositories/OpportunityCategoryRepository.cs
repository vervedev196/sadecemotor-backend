using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Repositories;

public class OpportunityCategoryRepository(ApplicationDbContext dbContext) : 
    GenericRepository<ApplicationDbContext, OpportunityCategory>(dbContext), IOpportunityCategoryRepository;
