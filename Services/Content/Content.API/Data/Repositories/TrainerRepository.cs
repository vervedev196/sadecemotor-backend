using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class TrainerRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Trainer>(dbContext), ITrainerRepository {}
public class PersonRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Person>(dbContext), IPersonRepository {}