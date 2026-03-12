namespace QaApp.Core.Entities;

public class Answer
{
    public int Id { get; set; }

    public string Body { get; set; } = "";

    public int QuestionId { get; set; }

    public Question? Question { get; set; }

    public int UserId { get; set; }

    public AppUser? User { get; set; }

    public bool IsAccepted { get; set; }

    public List<Comment> Comments { get; set; } = new();
}