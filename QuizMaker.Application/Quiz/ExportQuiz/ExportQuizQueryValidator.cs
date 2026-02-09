using FluentValidation;

namespace QuizMaker.Application.Quiz.ExportQuiz
{
    public class ExportQuizQueryValidator : AbstractValidator<ExportQuizQuery>
    {
        public ExportQuizQueryValidator()
        {
            RuleFor(q => q.QuizId)
            .NotEmpty()
            .NotNull();

            RuleFor(q => q.ExporterKey)
            .NotEmpty()
            .NotNull();
        }
    }
}
