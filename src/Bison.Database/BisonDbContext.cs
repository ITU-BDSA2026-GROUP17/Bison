using Bison.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bison.Database;

/// <summary>
/// Used for setting the basic set up of the database and saving any changes made to the database.
/// </summary>
/// <param name="options">The options to be used by this DbContext.</param>
public class BisonDbContext(DbContextOptions<BisonDbContext> options) : IdentityDbContext<User>(options)
{
    /// <exclude />
    public DbSet<Taxon> Taxons { get; set; }
    /// <exclude />
    public DbSet<Post> Posts { get; set; }

    /// <exclude />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

#pragma warning disable IDE0058
        modelBuilder.Entity<Taxon>()
            .HasIndex(t => t.DWC_TaxonId)
            .IsUnique();

        modelBuilder.Entity<Observation>();
        modelBuilder.Entity<Comment>();
        modelBuilder.Entity<Proposal>();
        modelBuilder.Entity<Post>()
            .Navigation(p => p.Author)
            .IsRequired()
            .AutoInclude();
#pragma warning restore IDE0058
    }

    /// <exclude />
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
                post.UpdatedAt = curr;

                if (entity.State == EntityState.Added)
                    post.CreatedAt = curr;
            }
        });

        return await base.SaveChangesAsync();
    }
}

/// <exclude />
internal class BisonContextFactory : IDesignTimeDbContextFactory<BisonDbContext>
{
    /// <exclude />
    public BisonDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<BisonDbContext>()
            .UseSqlite($"Data Source=:memory:");

        return new BisonDbContext(optionsBuilder.Options);
    }
}
