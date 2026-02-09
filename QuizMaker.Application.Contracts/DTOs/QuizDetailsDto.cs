namespace QuizMaker.Application.Contracts.DTOs;

public record QuizDetailsDto(
    Guid Id,
    string Name,
    IReadOnlyCollection<QuizQuestionDto> Questions
);
