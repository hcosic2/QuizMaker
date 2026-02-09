using MediatR;
using QuizMaker.Application.Contracts.Interfaces;

namespace QuizMaker.Application.Quiz.DeleteQuiz;

public class DeleteQuizCommandHandler(IQuizRepository repository)
        : IRequestHandler<DeleteQuizCommand>
{
    public async Task Handle(
        DeleteQuizCommand request,
        CancellationToken cancellationToken)
    {
        var quiz = await repository.GetByIdAsync(
            request.Id,
            cancellationToken) 
            ?? throw new KeyNotFoundException($"Quiz with '{request.Id}' id not found.");

        quiz.MarkAsDeleted();

        await repository.SaveChangesAsync(cancellationToken);
    }
}
