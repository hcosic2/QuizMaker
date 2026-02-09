using FluentValidation;

namespace QuizMaker.Application.Quiz.UpdateQuiz;

public class UpdateQuizCommandValidator : AbstractValidator<UpdateQuizCommand>
{
    public UpdateQuizCommandValidator()
    {
        RuleFor(q => q.QuizId)
            .NotEmpty()
            .NotNull();

        RuleFor(q => q.Questions)
            .NotEmpty()
            .NotNull();
    }
}
