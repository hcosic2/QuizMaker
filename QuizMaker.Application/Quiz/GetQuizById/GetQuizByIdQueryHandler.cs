using MediatR;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Application.Quiz.GetQuizById;

public class GetQuizByIdQueryHandler(IQuizRepository repository)
        : IRequestHandler<GetQuizByIdQuery, QuizDetailsDto>
{
    public async Task<QuizDetailsDto> Handle(
        GetQuizByIdQuery request,
        CancellationToken cancellationToken)
    {
        var quiz = await repository.GetByIdAsync(
            request.Id,
            cancellationToken)
            ?? throw new KeyNotFoundException($"Quiz with '{request.Id}' id not found");

        return new QuizDetailsDto(
            quiz.Id,
            quiz.Name,
            quiz.QuizQuestions
                .Select(q => 
                    new QuizQuestionDto(
                        q.QuestionId,
                        q.Question.Text))
                .ToList());
    }
}
