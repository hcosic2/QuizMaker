namespace QuizMaker.Application.Contracts.Interfaces;

public interface IQuizExporterProvider
{
    IReadOnlyCollection<IQuizExporter> GetAll();
    IQuizExporter? GetByKey(string key);
}
