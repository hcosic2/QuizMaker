using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Domain.Entities;

namespace QuizMaker.Application.Contracts.Interfaces;
public interface IQuestionRepository
{
    void Add(Question question);

    Task<IReadOnlyCollection<Question>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);

    Task<Question?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<QuestionListItemDto>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
