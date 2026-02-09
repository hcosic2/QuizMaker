using MediatR;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Application.Quiz.CreateQuiz;

public class CreateQuizCommandHandler(
    IQuizRepository quizRepository,
    IQuestionRepository questionRepository)
        : IRequestHandler<CreateQuizCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateQuizCommand command,
        CancellationToken cancellationToken)
    {
        var quiz = new Domain.Entities.Quiz(command.Name);

        await QuizHelper.ApplyAsync(
            quiz,
            command.Questions,
            questionRepository,
            cancellationToken);

        quizRepository.Add(quiz);
        await quizRepository.SaveChangesAsync(cancellationToken);

        return quiz.Id;
    }
}
