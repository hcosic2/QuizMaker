using QuizMaker.Application.Contracts.Interfaces;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

namespace QuizMaker.Infrastructure.Exporters;

public class QuizExporterProvider : IQuizExporterProvider
{
    private readonly CompositionContainer _container;

    [ImportMany]
    public IEnumerable<IQuizExporter> Exporters { get; set; } = null!;

    public QuizExporterProvider(string pluginPath)
    {
        var catalog = new AggregateCatalog();
        catalog.Catalogs.Add(new DirectoryCatalog(pluginPath));

        _container = new CompositionContainer(catalog);
        _container.ComposeParts(this);
    }

    public IReadOnlyCollection<IQuizExporter> GetAll()
        => Exporters.ToList();

    public IQuizExporter? GetByKey(string key)
        => Exporters.SingleOrDefault(x =>
            x.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
}
