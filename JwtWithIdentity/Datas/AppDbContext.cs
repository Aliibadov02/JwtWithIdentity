using Microsoft.EntityFrameworkCore;
using JwtWithIdentity.Models.Entities.Concretes;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace JwtWithIdentity.Datas;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AddToDoItem>()
            .HasOne(x => x.User)
            .WithMany(x => x.ToDoItems)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }



    // DBset

    public DbSet<AddToDoItem> ToDoItems { get; set; }
}
