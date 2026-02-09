using Microsoft.EntityFrameworkCore;
using QuizMaker.Domain.Entities;

namespace QuizMaker.Infrastructure.Db.Persistance;

public class QuizMakerDbContext(DbContextOptions<QuizMakerDbContext> options) : DbContext(options)
{
    public DbSet<Quiz> Quizzes => Set<Quiz>();

    public DbSet<Question> Questions => Set<Question>();

    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Quiz>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(x => x.Name);

            builder.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Question>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Text)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.Answer)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(x => x.Text)
                .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<QuizQuestion>(builder =>
        {
            builder.HasKey(x => new { x.QuizId, x.QuestionId });

            builder.HasOne(x => x.Quiz)
                .WithMany(x => x.QuizQuestions)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Question)
                .WithMany(x => x.QuizQuestions)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x =>
                !x.Quiz.IsDeleted &&
                !x.Question.IsDeleted
            );
        });
    }
}
