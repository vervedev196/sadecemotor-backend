using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;


public class BlogContentReactionRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, BlogContentReaction>(dbContext), IBlogContentReactionRepository
{
}