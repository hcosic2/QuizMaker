using MediatR;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts;

namespace QuizMaker.Application.Question.GetQuestions;

public record GetQuestionsQuery(
    string? Search,
    int Page,
    int PageSize
) : IRequest<PagedResult<QuestionListItemDto>>;