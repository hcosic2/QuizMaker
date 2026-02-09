using MediatR;
using QuizMaker.Application.Contracts;

namespace QuizMaker.Application.Quiz.ExportQuiz;

public record ExportQuizQuery(
    Guid QuizId,
    string ExporterKey
) : IRequest<ExportResult>;
