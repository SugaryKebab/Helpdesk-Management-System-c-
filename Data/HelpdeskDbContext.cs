using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Data;

public class HelpdeskDbContext : DbContext
{
    public HelpdeskDbContext(DbContextOptions<HelpdeskDbContext> options) : base(options) { }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
    public DbSet<Priority> Priorities => Set<Priority>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Organization>(e =>
        {
            e.ToTable("organization");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        b.Entity<AppUser>(e =>
        {
            e.ToTable("app_user");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.OrgId).HasColumnName("org_id").HasColumnType("char(36)");
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.Password).HasColumnName("password").HasMaxLength(256).IsRequired();
            e.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(45);
            e.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(45);
            e.Property(x => x.UserRole).HasColumnName("user_role").HasConversion<string>();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Organization).WithMany(o => o.Users).HasForeignKey(x => x.OrgId);
        });

        b.Entity<Category>(e =>
        {
            e.ToTable("category");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.OrgId).HasColumnName("org_id").HasColumnType("char(36)");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            e.Property(x => x.ParentId).HasColumnName("parent_id").HasColumnType("char(36)");
            e.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId);
        });

        b.Entity<Team>(e =>
        {
            e.ToTable("team");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.OrgId).HasColumnName("org_id").HasColumnType("char(36)");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        b.Entity<TeamMember>(e =>
        {
            e.ToTable("team_member");
            e.HasKey(x => new { x.TeamId, x.UserId });
            e.Property(x => x.TeamId).HasColumnName("team_id").HasColumnType("char(36)");
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("char(36)");
            e.HasOne(x => x.Team).WithMany(t => t.Members).HasForeignKey(x => x.TeamId);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        b.Entity<Ticket>(e =>
        {
            e.ToTable("ticket");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.OrgId).HasColumnName("org_id").HasColumnType("char(36)");
            e.Property(x => x.RequesterId).HasColumnName("requester_id").HasColumnType("char(36)");
            e.Property(x => x.Subject).HasColumnName("subject").IsRequired();
            e.Property(x => x.Body).HasColumnName("body").IsRequired();
            e.Property(x => x.StatusId).HasColumnName("status_id");
            e.Property(x => x.PriorityId).HasColumnName("priority_id");
            e.Property(x => x.CategoryId).HasColumnName("category_id").HasColumnType("char(36)");
            e.Property(x => x.AssignedUserId).HasColumnName("assigned_user_id").HasColumnType("char(36)");
            e.Property(x => x.AssignedTeamId).HasColumnName("assigned_team_id").HasColumnType("char(36)");
            e.Property(x => x.IsInternal).HasColumnName("is_internal");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.ClosedAt).HasColumnName("closed_at");

            e.HasOne(x => x.Requester).WithMany().HasForeignKey(x => x.RequesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AssignedUser).WithMany().HasForeignKey(x => x.AssignedUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AssignedTeam).WithMany().HasForeignKey(x => x.AssignedTeamId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId);
            e.HasOne(x => x.Priority).WithMany().HasForeignKey(x => x.PriorityId);
        });

        b.Entity<TicketComment>(e =>
        {
            e.ToTable("ticket_comment");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)");
            e.Property(x => x.OrgId).HasColumnName("org_id").HasColumnType("char(36)");
            e.Property(x => x.TicketId).HasColumnName("ticket_id").HasColumnType("char(36)");
            e.Property(x => x.AuthorId).HasColumnName("author_id").HasColumnType("char(36)");
            e.Property(x => x.Body).HasColumnName("body").IsRequired();
            e.Property(x => x.IsInternal).HasColumnName("is_internal");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.HasOne(x => x.Ticket).WithMany(t => t.Comments).HasForeignKey(x => x.TicketId);
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<TicketStatus>(e =>
        {
            e.ToTable("ticket_status");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
            e.Property(x => x.IsFinal).HasColumnName("is_final");
            e.Property(x => x.SortOrder).HasColumnName("sort_order");
        });

        b.Entity<Priority>(e =>
        {
            e.ToTable("priority");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
            e.Property(x => x.SortOrder).HasColumnName("sort_order");
        });
    }
}
