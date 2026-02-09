namespace QuizMaker.Domain.Entities;

using System;

public class Quiz : BaseEntity
{
    private readonly List<QuizQuestion> _quizQuestions = [];

    private Quiz() { }

    public Quiz(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Quiz name is required.", nameof(name));

        Name = name;
        CreatedAt = DateTime.UtcNow;
    }

    public string Name { get; private set; } = null!;

    public IReadOnlyCollection<QuizQuestion> QuizQuestions => _quizQuestions.AsReadOnly();

    public void UpdateName(string name)
    {
        Name = name;
        MarkAsUpdated();
    }

    public void AddQuestion(Question question)
    {
        if (_quizQuestions.Any(x => x.QuestionId == question.Id))
            return;

        _quizQuestions.Add(new QuizQuestion(this, question));
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveQuestion(Guid questionId)
    {
        var quizQuestion = _quizQuestions
            .FirstOrDefault(x => x.QuestionId == questionId);

        if (quizQuestion is null)
            return;

        _quizQuestions.Remove(quizQuestion);
        MarkAsUpdated();
    }


    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Quiz name is required");

        Name = name;
        MarkAsUpdated();
    }

    public void ClearQuestions()
    {
        _quizQuestions.Clear();
    }
}
