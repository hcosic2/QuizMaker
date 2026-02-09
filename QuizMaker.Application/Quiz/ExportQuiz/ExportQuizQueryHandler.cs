using MediatR;
using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Application.Contracts;
using QuizMaker.Application.Quiz.ExportQuiz;

public sealed class ExportQuizQueryHandler(
    IQuizRepository quizRepository,
    IQuizExporterProvider exporterProvider)
        : IRequestHandler<ExportQuizQuery, ExportResult>
{
    public async Task<ExportResult> Handle(
        ExportQuizQuery request,
        CancellationToken cancellationToken)
    {
        var quiz = await quizRepository.GetByIdAsync(
            request.QuizId,
            cancellationToken)
            ?? throw new KeyNotFoundException(
                $"Quiz '{request.QuizId}' not found");

        var exporter = exporterProvider.GetByKey(
            request.ExporterKey);

        return exporter == null
            ? throw new KeyNotFoundException(
                $"Exporter '{request.ExporterKey}' not found")
            : exporter.Export(quiz);
    }
}
