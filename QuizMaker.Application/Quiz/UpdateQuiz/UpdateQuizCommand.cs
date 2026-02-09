using MediatR;
using QuizMaker.Application.Contracts.DTOs;

namespace QuizMaker.Application.Quiz.UpdateQuiz;

public record UpdateQuizCommand(
    Guid QuizId,
    string Name,
    IReadOnlyCollection<QuizInputDto> Questions
) : IRequest;