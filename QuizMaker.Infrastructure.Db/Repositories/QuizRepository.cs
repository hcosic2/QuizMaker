using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts;
using QuizMaker.Domain.Entities;
using QuizMaker.Infrastructure.Db.Persistance;
using Microsoft.EntityFrameworkCore;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Infrastructure.Db.Repositories;

public class QuizRepository(QuizMakerDbContext context) : IQuizRepository
{
    private readonly DbSet<Quiz> _quizzes = context.Set<Quiz>();

    public async Task<PagedResult<QuizListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _quizzes
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuizListItemDto(
                q.Id,
                q.Name,
                q.QuizQuestions.Count,
                q.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<QuizListItemDto>(
            items,
            totalCount,
            page,
            pageSize);
    }

    public async Task<Quiz?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _quizzes
            .Include(x => x.QuizQuestions)
            .ThenInclude(x => x.Question)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Add(Quiz quiz)
    {
        _quizzes.Add(quiz);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
