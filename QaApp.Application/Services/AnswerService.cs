using QaApp.Core.Entities;
using QaApp.Core.Interfaces;

namespace QaApp.Application.Services;

public class AnswerService
{
    private readonly IRepository<Answer> _repo;

    public AnswerService(IRepository<Answer> repo)
    {
        _repo = repo;
    }


    public void AddAnswer(
        int questionId,
        string body,
        int userId
    )
    {
        var a = new Answer
        {
            QuestionId = questionId,
            Body = body,
            UserId = userId
        };

        _repo.Add(a);

        _repo.Save();
    }


    public void Accept(int id, int userId)
    {
        var ans = _repo.Get(id);

        if (ans == null)
            return;

        ans.IsAccepted = true;

        _repo.Update(ans);

        _repo.Save();
    }


    public void Delete(int id, int userId)
    {
        var a = _repo.Get(id);

        if (a == null)
            return;

        if (a.UserId != userId)
            return;

        _repo.Delete(id);

        _repo.Save();
    }
}