namespace QuizMaker.Application.Quiz.GetQuizzes;

using MediatR;
using QuizMaker.Application.Contracts;
using QuizMaker.Application.Contracts.DTOs;

public record GetQuizzesQuery(
    int Page,
    int PageSize
) : IRequest<PagedResult<QuizListItemDto>>;
