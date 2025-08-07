using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Models;

namespace Marketplace.Data.Relational.Repositories;

public class OutgoingLogRepository(ApplicationDbContext dbContext) :
    GenericRepository<ApplicationDbContext, OutgoingRequestLog>(dbContext), IOutgoingLogRepository;