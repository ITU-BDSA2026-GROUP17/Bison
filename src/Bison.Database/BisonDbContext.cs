using Bison.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bison.Database;

public class BisonDbContext(DbContextOptions<BisonDbContext> options) : IdentityDbContext<User>(options)
{
    public DbSet<Taxon> Taxons { get; set; }
    public DbSet<Post> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Taxon>()
            .HasIndex(c => c.DWC_TaxonId)
            .IsUnique();

        modelBuilder.Entity<Observation>();
        modelBuilder.Entity<Comment>();
        modelBuilder.Entity<Proposal>();
        modelBuilder.Entity<Post>()
            .Navigation(pro => pro.Author)
            .AutoInclude();
    }

    public async Task<int> SaveChangesAsync()
    {
        var selectedEntityList = ChangeTracker.Entries()
            .Where(x => (x.Entity is Post) &&
                        (x.State == EntityState.Added || x.State == EntityState.Modified)).ToList();

        selectedEntityList.ForEach(entity =>
        {
            if (entity.Entity is Post post)
            {
                var curr = DateTime.Now;
                //curr = curr.AddTicks(-(curr.Ticks % TimeSpan.TicksPerSecond)); // remove sub-second precision
                post.UpdatedAt = curr;

                if (entity.State == EntityState.Added)
                    post.CreatedAt = curr;
            }
        });

        return await base.SaveChangesAsync();
    }
}

internal class BisonContextFactory : IDesignTimeDbContextFactory<BisonDbContext>
{
    public BisonDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BisonDbContext>();
        optionsBuilder.UseSqlite($"Data Source=:memory:");

        return new BisonDbContext(optionsBuilder.Options);
    }
}
