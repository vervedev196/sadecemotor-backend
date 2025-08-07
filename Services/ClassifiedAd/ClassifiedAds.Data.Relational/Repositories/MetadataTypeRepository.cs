using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class MetadataTypeRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, MetadataType>(dbContext), IMetadataTypeRepository;