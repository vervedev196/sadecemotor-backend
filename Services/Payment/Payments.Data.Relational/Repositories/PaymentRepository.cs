using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Repositories;

public class PaymentRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Payment>(dbContext), IPaymentRepository;