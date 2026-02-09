using QuizMaker.Domain.Entities;

namespace QuizMaker.Application.Contracts.Interfaces;

public interface IQuizExporter
{
    string Key { get; }
    string DisplayName { get; }

    ExportResult Export(Quiz quiz);
}
