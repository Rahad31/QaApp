namespace QaApp.Core.Entities;

public class AppUser
{
    public int Id { get; set; }

    public string UserName { get; set; } = "";

    public List<Question> Questions { get; set; } = new();

    public List<Answer> Answers { get; set; } = new();

    public List<Comment> Comments { get; set; } = new();
}