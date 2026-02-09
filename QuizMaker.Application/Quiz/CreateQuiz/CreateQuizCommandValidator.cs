using FluentValidation;

namespace QuizMaker.Application.Quiz.CreateQuiz
{
    public class CreateQuizCommandValidator : AbstractValidator<CreateQuizCommand>
    {
        public CreateQuizCommandValidator()
        {
            RuleFor(q => q.Name)
            .NotEmpty()
            .NotNull();

            RuleFor(q => q.Questions)
                .NotEmpty()
                .NotNull();
        }
    }
}
