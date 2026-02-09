using MediatR;

namespace QuizMaker.Application.Quiz.DeleteQuiz;

public record DeleteQuizCommand(Guid Id) : IRequest;
