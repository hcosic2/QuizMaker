namespace QuizMaker.Application.Contracts.DTOs;

public record QuizListItemDto(
    Guid Id,
    string Name,
    int QuestionCount,
    DateTime CreatedAt
);