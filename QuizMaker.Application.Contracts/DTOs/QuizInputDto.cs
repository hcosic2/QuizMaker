namespace QuizMaker.Application.Contracts.DTOs;

public record QuizInputDto(
    Guid? QuestionId,
    string Text,
    string Answer
);
