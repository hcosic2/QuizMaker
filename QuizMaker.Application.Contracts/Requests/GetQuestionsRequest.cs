namespace QuizMaker.Application.Contracts.Requests;

public record GetQuestionsRequest(
    string? SearchText,
    int Page = 1,
    int PageSize = 10
);
