using MediatR;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Extensions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IPublisher publisher) : DbContext(options)
{
    public DbSet<Album> Albums { get; set; }
    public DbSet<AlbumImage> AlbumImages { get; set; }
    public DbSet<AccountCommunity> AccountCommunities { get; set; }
    public DbSet<AccountEvent> AccountEvents { get; set; }
    public DbSet<ClassifiedAdPost> ClassifiedAdPosts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<CommentLike> CommentLikes { get; set; }
    public DbSet<Community> Communities { get; set; }
    public DbSet<CommunityComplain> CommunityComplains { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMessage> ConversationMessages { get; set; }
    public DbSet<ConversationComplain> ConversationComplains { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventComplain> EventComplains { get; set; }
    public DbSet<EventPost> EventPosts { get; set; }
    public DbSet<Friendship> Friendships { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<PostCommunity> PostCommunities { get; set; }
    public DbSet<PostComplain> PostComplaints { get; set; }
    public DbSet<PostLike> PostLikes { get; set; }
    public DbSet<PostMedia> PostMedias { get; set; }
    public DbSet<RoutePost> RoutePosts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        if (result > 0)
        {
            await publisher.DispatchDomainEvents(this);
        }

        return result;
    }
}