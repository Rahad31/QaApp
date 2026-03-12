using Microsoft.AspNetCore.Mvc;
using QaApp.Application.Services;

public class AnswersController : Controller
{
    private readonly AnswerService service;

    public AnswersController(
        AnswerService service
    )
    {
        this.service = service;
    }

    [HttpPost]
    public IActionResult Add(
        int questionId,
        string body
    )
    {
        service.AddAnswer(
            questionId,
            body,
            1
        );

        return RedirectToAction(
            "Details",
            "Questions",
            new { id = questionId });
    }

    public IActionResult Accept(int id)
    {
        service.Accept(id, 1);

        return RedirectToAction("Index",
            "Questions");
    }

    public IActionResult Delete(int id)
    {
        service.Delete(id, 1);

        return RedirectToAction(
            "Index",
            "Questions");
    }
}