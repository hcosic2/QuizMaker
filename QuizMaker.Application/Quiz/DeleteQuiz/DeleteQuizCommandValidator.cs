using FluentValidation;

namespace QuizMaker.Application.Quiz.DeleteQuiz
{
    public class DeleteQuizCommandValidator : AbstractValidator<DeleteQuizCommand>
    {
        public DeleteQuizCommandValidator()
        {
            RuleFor(q => q.Id)
            .NotEmpty()
            .NotNull();
        }
    }
}
