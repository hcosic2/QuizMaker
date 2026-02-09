namespace QuizMaker.Application.Contracts.Interfaces;

using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Domain.Entities;

public interface IQuizRepository
{
    Task<PagedResult<QuizListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<Quiz?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    void Add(Quiz quiz);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
