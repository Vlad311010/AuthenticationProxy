using App.Interfaces;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DbContexts;

public partial class UsersContext : DbContext, IUsersDbContext
{
    public UsersContext()
    {
    }

    public UsersContext(DbContextOptions<UsersContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public async Task SaveChangesAsync()
    {
        await base.SaveChangesAsync();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasIndex(e => e.Email, "Accounts_Email_IDX").IsUnique();

            entity.HasIndex(e => e.Login, "Accounts_Login_IDX").IsUnique();

            entity.Property(e => e.Login).HasMaxLength(128);
            entity.Property(e => e.Email).HasMaxLength(256);

            entity.Property(e => e.PasswordHash).HasMaxLength(256);

            entity.HasOne(d => d.Role).WithMany()
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasIndex(e => e.AccountId, "Profiles_AccountId_IDX").IsUnique();

            entity.HasOne(d => d.Account).WithOne(p => p.Profile).HasForeignKey<Profile>(d => d.AccountId);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(e => e.Hash, "RefreshTokens_Hash_IDX");

            entity.Property(e => e.Hash).HasMaxLength(256);

            entity.HasOne(d => d.ReplacedByToken).WithMany().HasForeignKey(d => d.ReplacedByTokenId);

            entity.HasOne(d => d.Session).WithMany(p => p.RefreshTokens).HasForeignKey(d => d.SessionId);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "Roles_Name_IDX").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(42).HasColumnType("TEXT(42)");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.Property(e => e.UserAgent).HasMaxLength(256);
            entity.Property(e => e.DeviceName).HasMaxLength(128);
            entity.Property(e => e.IpAddress).HasMaxLength(128);

            entity.HasOne(d => d.Account).WithMany(p => p.Sessions).HasForeignKey(d => d.AccountId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
