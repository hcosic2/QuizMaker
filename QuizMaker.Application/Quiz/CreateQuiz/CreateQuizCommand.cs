using MediatR;
using QuizMaker.Application.Contracts.DTOs;

namespace QuizMaker.Application.Quiz.CreateQuiz;
public record CreateQuizCommand(
    string Name,
    IReadOnlyCollection<QuizInputDto> Questions
) : IRequest<Guid>;
