namespace QuizMaker.Domain.Entities;

public class Question : BaseEntity
{
    public Question() { }

    public Question(string text, string answer)
    {
        Text = text;
        Answer = answer;
    }

    public string Text { get; private set; } = null!;

    public string Answer { get; private set; } = null!;

    public ICollection<QuizQuestion> QuizQuestions { get; private set; } = [];

    public void Update(string text, string answer)
    {
        Text = text;
        Answer = answer;
        MarkAsUpdated();
    }

    public static Question Create(string text, string answer)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Question text is required");

        if (string.IsNullOrWhiteSpace(answer))
            throw new ArgumentException("Answer is required");

        return new Question(text, answer);
    }
}
