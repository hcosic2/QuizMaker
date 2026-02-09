using MediatR;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Application.Quiz.UpdateQuiz;

public sealed class UpdateQuizCommandHandler(
    IQuizRepository quizRepository,
    IQuestionRepository questionRepository)
        : IRequestHandler<UpdateQuizCommand>
{
    public async Task Handle(
        UpdateQuizCommand command,
        CancellationToken cancellationToken)
    {
        var quiz = await quizRepository.GetByIdAsync(
            command.QuizId,
            cancellationToken)
            ?? throw new KeyNotFoundException($"Quiz with '{command.QuizId}' id not found");

        quiz.Rename(command.Name);

        await QuizHelper.ApplyAsync(
            quiz,
            command.Questions,
            questionRepository,
            cancellationToken);

        quiz.MarkAsUpdated();

        await quizRepository.SaveChangesAsync(cancellationToken);
    }
}
