namespace QuizMaker.Application.Contracts;

public record ExportResult(
    byte[] Content,
    string ContentType,
    string FileName
);
