namespace QuizMaker.Domain.Entities;

public class QuizQuestion
{
    public Guid QuizId { get; private set; }
    public Quiz Quiz { get; private set; } = null!;

    public Guid QuestionId { get; private set; }
    public Question Question { get; private set; } = null!;

    private QuizQuestion() { }

    public QuizQuestion(Quiz quiz, Question question)
    {
        Quiz = quiz;
        QuizId = quiz.Id;

        Question = question;
        QuestionId = question.Id;
    }
}