using QaApp.Core.Entities;
using QaApp.Core.Interfaces;

namespace QaApp.Application.Services;

public class CommentService
{
    private readonly IRepository<Comment> _repo;

    public CommentService(
        IRepository<Comment> repo
    )
    {
        _repo = repo;
    }


    public void AddToQuestion(
        int questionId,
        string text,
        int userId
    )
    {
        var c = new Comment
        {
            QuestionId = questionId,
            Text = text,
            UserId = userId
        };

        _repo.Add(c);

        _repo.Save();
    }


    public void AddToAnswer(
        int answerId,
        string text,
        int userId
    )
    {
        var c = new Comment
        {
            AnswerId = answerId,
            Text = text,
            UserId = userId
        };

        _repo.Add(c);

        _repo.Save();
    }


    public void Delete(int id, int userId)
    {
        var c = _repo.Get(id);

        if (c == null)
            return;

        if (c.UserId != userId)
            return;

        _repo.Delete(id);

        _repo.Save();
    }
}