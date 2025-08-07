using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class ContactFormRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, ContactForm>(dbContext), IContactFormRepository
{
}