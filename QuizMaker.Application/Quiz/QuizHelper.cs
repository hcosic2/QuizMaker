using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace QuizMaker.Application.Quiz;

public static class QuizHelper
{
    public static async Task ApplyAsync(
        Domain.Entities.Quiz quiz,
        IEnumerable<QuizInputDto> questions,
        IQuestionRepository questionRepository,
        CancellationToken cancellationToken)
    {
        quiz.ClearQuestions();

        foreach (var q in questions)
        {
            Domain.Entities.Question question;

            if (q.QuestionId.HasValue)
            {
                question = await questionRepository
                    .GetByIdAsync(q.QuestionId.Value, cancellationToken)
                    ?? throw new KeyNotFoundException(
                        $"Question {q.QuestionId} not found");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(q.Text) ||
                    string.IsNullOrWhiteSpace(q.Answer))
                {
                    throw new ValidationException(
                        "New question requires both text and answer.");
                }

                question = Domain.Entities.Question.Create(q.Text, q.Answer);
                questionRepository.Add(question);
            }

            quiz.AddQuestion(question);
        }
    }
}
