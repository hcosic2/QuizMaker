using MediatR;
using QuizMaker.Application.Contracts;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Application.Quiz.GetQuizzes;

public class GetQuizzesHandler(IQuizRepository quizRepository)
        : IRequestHandler<GetQuizzesQuery, PagedResult<QuizListItemDto>>
{
    public async Task<PagedResult<QuizListItemDto>> Handle(
        GetQuizzesQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 10 : request.PageSize;

        return await quizRepository.GetPagedAsync(
            page,
            pageSize,
            cancellationToken);
    }
}
