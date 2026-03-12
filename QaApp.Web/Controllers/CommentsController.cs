using Microsoft.AspNetCore.Mvc;
using QaApp.Application.Services;

public class CommentsController : Controller
{
    private readonly CommentService service;

    public CommentsController(
        CommentService service
    )
    {
        this.service = service;
    }

    [HttpPost]
    public IActionResult AddToQuestion(
        int questionId,
        string text
    )
    {
        service.AddToQuestion(
            questionId,
            text,
            1);

        return RedirectToAction(
            "Details",
            "Questions",
            new { id = questionId });
    }

    public IActionResult Delete(int id)
    {
        service.Delete(id, 1);

        return RedirectToAction(
            "Index",
            "Questions");
    }
}