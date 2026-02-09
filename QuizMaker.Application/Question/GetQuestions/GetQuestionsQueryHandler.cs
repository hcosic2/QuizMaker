using MediatR;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Application.Contracts;

namespace QuizMaker.Application.Question.GetQuestions;

public class GetQuestionsQueryHandler(IQuestionRepository repository)
        : IRequestHandler<GetQuestionsQuery, PagedResult<QuestionListItemDto>>
{
    public Task<PagedResult<QuestionListItemDto>> Handle(
        GetQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        return repository.SearchAsync(
            request.Search,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}
