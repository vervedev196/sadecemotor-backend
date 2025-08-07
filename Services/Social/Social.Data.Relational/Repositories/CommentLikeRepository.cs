using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.Data.Relational.Repositories;

public class CommentLikeRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, CommentLike>(dbContext), ICommentLikeRepository;