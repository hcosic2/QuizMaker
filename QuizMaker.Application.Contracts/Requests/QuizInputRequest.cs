using QuizMaker.Application.Contracts.DTOs;

namespace QuizMaker.Application.Contracts.Requests;

public record QuizInputRequest(
    string Name,
    IReadOnlyCollection<QuizInputDto> Questions
);
