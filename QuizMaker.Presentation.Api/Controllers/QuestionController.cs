using MediatR;
using Microsoft.AspNetCore.Mvc;
using QuizMaker.Application.Contracts.DTOs;
using QuizMaker.Application.Contracts.Requests;
using QuizMaker.Application.Contracts;
using QuizMaker.Application.Question.GetQuestions;

namespace QuizMaker.Presentation.Api.Controllers;

[ApiController]
[Route("api/questions")]
public class QuestionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<QuestionListItemDto>>> GetQuestions(
        [FromQuery] GetQuestionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetQuestionsQuery(
                request.SearchText,
                request.Page,
                request.PageSize),
            cancellationToken);

        return Ok(result);
    }
}
