namespace QaApp.Core.Entities;

public class Comment
{
    public int Id { get; set; }

    public string Text { get; set; } = "";

    public int UserId { get; set; }

    public AppUser? User { get; set; }

    public int? QuestionId { get; set; }

    public Question? Question { get; set; }

    public int? AnswerId { get; set; }

    public Answer? Answer { get; set; }
}