using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class CommunicationPermissionRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, CommunicationPermission>(dbContext), ICommunicationPermissionRepository;