namespace QaApp.Core.Entities;

public class Question
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Body { get; set; } = "";

    public int UserId { get; set; }

    public AppUser? User { get; set; }

    public List<Answer> Answers { get; set; } = new();

    public List<Comment> Comments { get; set; } = new();
}