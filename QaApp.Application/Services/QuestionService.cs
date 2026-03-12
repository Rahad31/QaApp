using QaApp.Core.Entities;
using QaApp.Core.Interfaces;

namespace QaApp.Application.Services;

public class QuestionService
{
    private readonly IRepository<Question> _repo;

    public QuestionService(IRepository<Question> repo)
    {
        _repo = repo;
    }


    public List<Question> GetAll()
    {
        return _repo.GetAll();
    }


    public Question? Get(int id)
    {
        return _repo.Get(id);
    }


    public void Create(Question q, int userId)
    {
        q.UserId = userId;

        _repo.Add(q);

        _repo.Save();
    }


    public void Update(Question q, int userId)
    {
        var old = _repo.Get(q.Id);

        if (old == null)
            return;

        if (old.UserId != userId)
            return;

        old.Title = q.Title;
        old.Body = q.Body;

        _repo.Update(old);

        _repo.Save();
    }


    public void Delete(int id, int userId)
    {
        var q = _repo.Get(id);

        if (q == null)
            return;

        if (q.UserId != userId)
            return;

        _repo.Delete(id);

        _repo.Save();
    }
}