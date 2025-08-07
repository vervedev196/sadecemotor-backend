using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class SeoDataRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, SeoData>(dbContext), ISeoDataRepository
{
}