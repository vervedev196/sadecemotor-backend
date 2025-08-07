using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class Role : IdentityRole<Guid>, IEntity;