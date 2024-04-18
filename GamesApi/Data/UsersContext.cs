using GamesApi.Models;
using Microsoft.EntityFrameworkCore;

public partial class UsersContext : DbContext
{
    public virtual DbSet<User> Users { get; set;}

    public UsersContext()
    {

    }
    public UsersContext(DbContextOptions<UsersContext> options)
        :base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_user");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.ToTable("users", "video_games");
            entity.Property(e => e.Name).HasColumnName("name").IsRequired();
            entity.Property(e => e.Password).HasColumnName("password").IsRequired();
            entity.Property(e => e.Role).HasColumnName("role").IsRequired();
        });
    }

}
