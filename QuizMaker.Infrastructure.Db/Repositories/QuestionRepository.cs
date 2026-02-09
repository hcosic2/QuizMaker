using Microsoft.EntityFrameworkCore;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts;
using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Domain.Entities;
using QuizMaker.Infrastructure.Db.Persistance;

namespace QuizMaker.Infrastructure.Db.Repositories;

public class QuestionRepository(QuizMakerDbContext context) : IQuestionRepository
{
    private readonly DbSet<Question> _questions = context.Set<Question>();

    public async Task<IReadOnlyCollection<Question>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        return await _questions
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Question?> GetByIdAsync(
        Guid id,
        CancellationToken ct)
    {
        return await _questions
            .FirstOrDefaultAsync(q => q.Id == id, ct);
    }

    public void Add(Question question)
    {
        _questions.Add(question);
    }

    public async Task<PagedResult<QuestionListItemDto>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _questions
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q => q.Text.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(q => q.Text)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuestionListItemDto(
                q.Id,
                q.Text))
            .ToListAsync(cancellationToken);

        return new PagedResult<QuestionListItemDto>(
            items,
            totalCount,
            page,
            pageSize);
    }
}
