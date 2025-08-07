using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class BrandPoolRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, BrandPool>(dbContext), IBrandPoolRepository;