using Mastera.Application.Common;
using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Command;
using Mastera.Application.CQRS.Query;
using Mastera.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mastera.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BusinessPartnerController : ControllerBase
{
    private readonly IMediator _mediator;
    public BusinessPartnerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-partners")]
    public async Task<IActionResult> GetBusinessPartners
        ([FromQuery]SearchRequest searchRequest , CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnerPaginatedHeaderQuery(searchRequest);
        
        var result = await _mediator.SendQueryAsync<GetBusinessPartnerPaginatedHeaderQuery,
            PaginatedResult<BusinessHeaderDTO>>(query , cancellationToken);
        
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBusinessPartnerDetailsById
        (Guid id , CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnerDetailsByIdQuery(id);
        
        var result = await _mediator.SendQueryAsync<GetBusinessPartnerDetailsByIdQuery, 
            BusinessPartnerDetailsDTO>(query , cancellationToken);
        
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost("upload-file")]
    public async Task<IActionResult> UploadFileAsync
        ([FromForm] BusinessPartnerUploadFileDTO dto, CancellationToken cancellationToken)
    {
        if (dto.Attachments == null || dto.Attachments.Length == 0)
        {
            return BadRequest("Attachment is required and must not be empty.");
        }
        var query = new UploadFileForBusinessPartnerCommand(dto);
        
        var result = await _mediator.SendCommandAsync<UploadFileForBusinessPartnerCommand, bool>
            (query, cancellationToken);
        
        if (!result)
        {
            return StatusCode(500, "An error occurred while uploading the file.");
        }

        return Ok("File uploaded successfully.");
    }
}