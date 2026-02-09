using MediatR;
using QuizMaker.Application.Contracts.DTOs;

namespace QuizMaker.Application.Quiz.GetQuizById;

public record GetQuizByIdQuery(Guid Id) : IRequest<QuizDetailsDto>;
