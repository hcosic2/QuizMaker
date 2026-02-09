using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Application.Contracts;
using QuizMaker.Domain.Entities;
using System.Text;
using System.ComponentModel.Composition;

namespace QuizMaker.Exporter.Csv;

[Export(typeof(IQuizExporter))]
public sealed class CsvQuizExporter : IQuizExporter
{
    public string Key => "csv";
    public string DisplayName => "CSV file";

    public ExportResult Export(Quiz quiz)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Question");

        foreach (var qq in quiz.QuizQuestions)
        {
            sb.AppendLine(Escape(qq.Question.Text));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());

        return new ExportResult(
            bytes,
            "text/csv",
            $"{quiz.Name}.csv"
        );
    }

    private static string Escape(string value)
        => $"\"{value.Replace("\"", "\"\"")}\"";
}