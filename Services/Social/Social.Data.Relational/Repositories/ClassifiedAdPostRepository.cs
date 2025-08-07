using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.Data.Relational.Repositories;

public class ClassifiedAdPostRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, ClassifiedAdPost>(dbContext), IClassifiedAdPostRepository;