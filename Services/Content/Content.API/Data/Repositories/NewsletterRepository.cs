using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class NewsletterRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Newsletter>(dbContext), INewsletterRepository
{
}