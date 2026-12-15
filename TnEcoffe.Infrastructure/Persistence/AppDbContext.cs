using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions;
using TnEcoffe.Infrastructure.Persistence.Conventions;

namespace TnEcoffe.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("unaccent");
        modelBuilder.HasDbFunction(typeof(SqlFunctions).GetMethod(nameof(SqlFunctions.Unaccent))!)
            .HasName("f_unaccent")
            .HasSchema("public");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.ApplyBaseEntityConventions();
        modelBuilder.ApplyEnumConventions();
    }
}
