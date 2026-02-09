namespace QuizMaker.Presentation.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Application.Contracts.Requests;
using QuizMaker.Application.Quiz.CreateQuiz;
using QuizMaker.Application.Quiz.DeleteQuiz;
using QuizMaker.Application.Quiz.ExportQuiz;
using QuizMaker.Application.Quiz.GetQuizById;
using QuizMaker.Application.Quiz.GetQuizzes;
using QuizMaker.Application.Quiz.UpdateQuiz;

[ApiController]
[Route("api/[controller]")]
public class QuizController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetQuizzes(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await mediator.Send(
            new GetQuizzesQuery(page, pageSize));

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuizDetailsDto>> GetQuizById(
    Guid id,
    CancellationToken cancellationToken)
    {
        var quiz = await mediator.Send(
            new GetQuizByIdQuery(id),
            cancellationToken);

        return Ok(quiz);
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuiz(
        [FromBody] QuizInputRequest request,
        CancellationToken cancellationToken)
    {
        var quizId = await mediator.Send(
            new CreateQuizCommand(
                request.Name,
                request.Questions),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetQuizById),
            new { id = quizId },
            quizId);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateQuiz(
    Guid id,
    QuizInputRequest request,
    CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UpdateQuizCommand(
                id,
                request.Name,
                request.Questions),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteQuiz(
    Guid id,
    CancellationToken cancellationToken)
    {
        await mediator.Send(
            new DeleteQuizCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("exporters")]
    public ActionResult<IReadOnlyCollection<ExporterDto>> GetExporters(
    [FromServices] IQuizExporterProvider provider)
    {
        var exporters = provider.GetAll()
            .Select(x => new ExporterDto(
                x.Key,
                x.DisplayName))
            .ToList();

        return Ok(exporters);
    }

    [HttpGet("{id:guid}/export")]
    public async Task<IActionResult> ExportQuiz(
    Guid id,
    [FromQuery] string format,
    CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ExportQuizQuery(id, format),
            cancellationToken);

        return File(
            result.Content,
            result.ContentType,
            result.FileName);
    }
}
