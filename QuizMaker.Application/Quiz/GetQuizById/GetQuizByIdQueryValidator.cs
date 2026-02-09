using FluentValidation;

namespace QuizMaker.Application.Quiz.GetQuizById
{
    public class GetQuizByIdQueryValidator : AbstractValidator<GetQuizByIdQuery>
    {
        public GetQuizByIdQueryValidator()
        {
            RuleFor(q => q.Id)
            .NotEmpty()
            .NotNull();
        }
    }
}
