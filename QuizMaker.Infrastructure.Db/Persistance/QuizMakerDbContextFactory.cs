using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace QuizMaker.Infrastructure.Db.Persistance;

public class QuizMakerDbContextFactory
    : IDesignTimeDbContextFactory<QuizMakerDbContext>
{
    public QuizMakerDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder =
            new DbContextOptionsBuilder<QuizMakerDbContext>();

        optionsBuilder.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection"));

        return new QuizMakerDbContext(optionsBuilder.Options);
    }
}
