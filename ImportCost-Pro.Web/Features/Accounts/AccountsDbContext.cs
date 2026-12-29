using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ImportCost_Pro.Features.Accounts;

public sealed class AppUser : IdentityUser<Guid>
{
    public Guid? ActiveWorkspaceId { get; set; }
    public string? PreferredCountry { get; set; }
    public string? PreferredCurrency { get; set; }
    public string? FavoriteCourier { get; set; }
}

public sealed class Workspace
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(120)] public string Name { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<WorkspaceMember> Members { get; set; } = new List<WorkspaceMember>();
}
public sealed class WorkspaceMember
{
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    [MaxLength(10)] public string Role { get; set; } = "Viewer";
}
public sealed class WorkspaceInvitation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    [MaxLength(64)] public string TokenHash { get; set; } = "";
    [MaxLength(10)] public string Role { get; set; } = "Viewer";
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
}

public sealed class SavedQuote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    [MaxLength(250)] public string Name { get; set; } = "";
    [MaxLength(250)] public string? Category { get; set; }
    [MaxLength(3)] public string PurchaseCurrency { get; set; } = "";
    [MaxLength(3)] public string DestinationCurrency { get; set; } = "";
    [MaxLength(2)] public string? Origin { get; set; }
    [MaxLength(2)] public string Destination { get; set; } = "";
    public decimal Price { get; set; }
    public decimal Exchange { get; set; }
    public decimal? DirectFreight { get; set; }
    public decimal? DirectFees { get; set; }
    public decimal? DirectTax { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Divisor { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public decimal? CourierRate { get; set; }
    public decimal? CourierQuote { get; set; }
    public decimal? CourierFees { get; set; }
    public decimal? CourierTax { get; set; }
    public decimal? DirectTotal { get; set; }
    public decimal? CourierTotal { get; set; }
    public bool Favorite { get; set; }
    public SavedQuoteThumbnail? Thumbnail { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped] public bool HasThumbnail { get; set; }
}

public sealed class SavedQuoteThumbnail
{
    public Guid QuoteId { get; set; }
    public SavedQuote Quote { get; set; } = null!;
    public byte[] Png { get; set; } = [];
}

public sealed class AccountsDbContext(DbContextOptions<AccountsDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options), IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys {get;set;}=null!;
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<WorkspaceInvitation> WorkspaceInvitations => Set<WorkspaceInvitation>();
    public DbSet<SavedQuote> SavedQuotes => Set<SavedQuote>();
    public DbSet<SavedQuoteThumbnail> SavedQuoteThumbnails => Set<SavedQuoteThumbnail>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("accounts");
        builder.Entity<AppUser>().Property(x=>x.PreferredCountry).HasMaxLength(2);
        builder.Entity<AppUser>().Property(x=>x.PreferredCurrency).HasMaxLength(3);
        builder.Entity<AppUser>().Property(x=>x.FavoriteCourier).HasMaxLength(120);
        builder.Entity<WorkspaceMember>().HasKey(x=>new{x.WorkspaceId,x.UserId});
        builder.Entity<WorkspaceMember>().HasOne(x=>x.Workspace).WithMany(x=>x.Members).HasForeignKey(x=>x.WorkspaceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<WorkspaceMember>().HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkspaceMember>().ToTable(t=>t.HasCheckConstraint("CK_WorkspaceMember_Role", "\"Role\" IN ('Owner','Editor','Viewer')"));
        builder.Entity<WorkspaceMember>().HasIndex(x=>x.WorkspaceId).IsUnique().HasFilter("\"Role\" = 'Owner'");
        builder.Entity<WorkspaceInvitation>().HasIndex(x=>x.TokenHash).IsUnique();
        builder.Entity<WorkspaceInvitation>().ToTable(t=>t.HasCheckConstraint("CK_WorkspaceInvitation_Role","\"Role\" IN ('Editor','Viewer')"));
        builder.Entity<WorkspaceInvitation>().HasOne(x=>x.Workspace).WithMany().HasForeignKey(x=>x.WorkspaceId);
        builder.Entity<SavedQuote>().HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<SavedQuote>().HasIndex(x=>new{x.UserId,x.CreatedAt});
        builder.Entity<SavedQuoteThumbnail>().HasKey(x=>x.QuoteId);
        builder.Entity<SavedQuoteThumbnail>().HasOne(x=>x.Quote).WithOne(x=>x.Thumbnail).HasForeignKey<SavedQuoteThumbnail>(x=>x.QuoteId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<SavedQuoteThumbnail>().ToTable(t=>t.HasCheckConstraint("CK_QuoteThumbnail_Size","octet_length(\"Png\") BETWEEN 1 AND 262144"));
        foreach(var property in builder.Entity<SavedQuote>().Metadata.GetProperties().Where(x=>x.ClrType==typeof(decimal)||x.ClrType==typeof(decimal?)))
            property.SetPrecision(28);
        foreach(var property in builder.Entity<SavedQuote>().Metadata.GetProperties().Where(x=>x.ClrType==typeof(decimal)||x.ClrType==typeof(decimal?)))
            property.SetScale(9);
    }
}
