using Microsoft.AspNetCore.Mvc;
using QaApp.Application.Services;
using QaApp.Core.Entities;

public class QuestionsController : Controller
{
    private readonly QuestionService service;

    public QuestionsController(
        QuestionService service
    )
    {
        this.service = service;
    }

    public IActionResult Index()
    {
        var list = service.GetAll();
        return View(list);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Question q)
    {
        service.Create(q, 1);

        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var q = service.Get(id);
        return View(q);
    }

    public IActionResult Delete(int id)
    {
        service.Delete(id, 1);

        return RedirectToAction("Index");
    }
}