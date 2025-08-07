using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Models;

namespace Identity.Data.Relational.Repositories;

public class OutgoingRequestLogRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, OutgoingRequestLog>(dbContext), IOutgoingLogRepository;