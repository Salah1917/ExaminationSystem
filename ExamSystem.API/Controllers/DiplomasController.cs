using ExamSystem.API.ViewModels.Diplomas;
using ExamSystem.Application.Features.Diplomas.Commands;
using ExamSystem.Application.Features.Diplomas.Commands.PublishDiploma;
using ExamSystem.Application.Features.Diplomas.Commands.UnpublishDiploma;
using ExamSystem.Application.Features.Diplomas.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers
{
    [Route("api/admin/diplomas")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DiplomasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDiplomas()
        {
            var response = await _mediator.Send(new GetAllDiplomasQuery());
            return response.Code switch
            {
                "DIPLOMAS_FOUND" => Ok(response),
                _ => BadRequest(response)
            };
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDiplomaById(Guid id)
        {
            var response = await _mediator.Send(new GetDiplomaByIdQuery(id));
            return response.Code switch
            {
                "DIPLOMA_FOUND" => Ok(response),
                "DIPLOMA_NOT_FOUND" => NotFound(response),
                _ => BadRequest(response)
            };
        }


        [HttpPost("create")]
        
        public async Task<IActionResult> CreateDiploma(CreateDiplomaViewModel request)
        {
            var response = await _mediator.Send(new CreateDiplomaCommand(request.Title, request.Description));
            return response.Code switch
            {
                "DIPLOMA_CREATED" => StatusCode(StatusCodes.Status201Created, response),
                "INVALID_TITLE" => UnprocessableEntity(response),
                "DIPLOMA_TITLE_EXISTS" => Conflict(response),
                _ => BadRequest(response)
            };
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDiplomaRequestDto request, CancellationToken cancellationToken)
        {
            var command = new UpdateDiplomaCommand(id , request.Title, request.Description);

            var response = await _mediator.Send(command, cancellationToken);

            return response.Code switch
            {
                "DIPLOMA_UPDATED" => Ok(response),
                "DIPLOMA_NOT_FOUND" => NotFound(response),
                "INVALID_TITLE" => UnprocessableEntity(response),
                "DIPLOMA_TITLE_EXISTS" => Conflict(response),
                _ => BadRequest(response)
            };
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteDiploma(Guid id)
        {
            var response = await _mediator.Send(new DeleteDiplomaCommand(id));
            return response.Code switch
            {
                "DIPLOMA_DELETED" => Ok(response),
                "DIPLOMA_NOT_FOUND" => NotFound(response),
                "DIPLOMA_HAS_ENROLLMENTS" => Conflict(response),
                _ => BadRequest(response)
            };
        }

        [HttpPatch("{id:guid}/publish")]
        public async Task<IActionResult> PublishDiploma([FromRoute] Guid id)
        {
            var response = await _mediator.Send(new PublishDiplomaCommand(id));
            return response.Code switch
            {
                "200" => Ok(response),
                "404" => NotFound(response),
                "409" => Conflict(response),
                _ => BadRequest(response)
            };
        }

        [HttpPatch("{id:guid}/unpublish")]
        public async Task<IActionResult> UnpublishDiploma([FromRoute] Guid id)
        {
            var response = await _mediator.Send(new UnpublishDiplomaCommand(id));
            return response.Code switch
            {
                "200" => Ok(response),
                "404" => NotFound(response),
                "409" => Conflict(response),
                _ => BadRequest(response)
            };
        }
    }
}
