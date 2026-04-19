using Mastera.Application.Common;
using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Command;
using Mastera.Application.CQRS.Query;
using Mastera.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Mastera.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BusinessPartnerController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _environment;
    public BusinessPartnerController(IMediator mediator, IWebHostEnvironment environment)
    {
        _mediator = mediator;
        _environment = environment;
    }

    [HttpPost("sync")]
    [Authorize]
    public async Task<IActionResult> SyncFromSap(
           [FromBody] BusinessPartnerSyncDto request,
           CancellationToken cancellationToken)
    {
        try
        {
            var command = new CreateBusinessPartnerCommand(request);

            var result = await _mediator.SendCommandAsync<CreateBusinessPartnerCommand, bool>
                (command, cancellationToken);

            return Ok(new
            {
                Message = "Business partners created or updated successfully",
                Success = result
            });
        }
        catch (DuplicateNameException ex)
        {
            return Conflict(ex.Message);
        }
       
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


    [HttpPost("edit-upload-file")]
    public async Task<IActionResult> EditUploadeFileAsync
       ([FromForm] BusinessPartnerUploadFileDTO dto, CancellationToken cancellationToken)
    {
        if (dto.Attachments == null || dto.Attachments.Length == 0)
        {
            return BadRequest("Attachment is required and must not be empty.");
        }
        var query = new UpdateUploadedFileForBusinessPartnerCommand(dto);

        var result = await _mediator.SendCommandAsync<UpdateUploadedFileForBusinessPartnerCommand, bool>
            (query, cancellationToken);

        if (!result)
        {
            return StatusCode(500, "An error occurred while uploading the file.");
        }

        return Ok("File Updated successfully.");
    }

    [HttpPost("uploadfiles")]
    public async Task<IActionResult> UploadFilesForBusinessPartners(
      CancellationToken cancellationToken)
    {
        var result = await _mediator.SendCommandAsync<UploadAllFilesCommands, bool>
          (new UploadAllFilesCommands(), cancellationToken);

        return Ok(result);
    }

    [HttpGet("get-partners")]
    public async Task<IActionResult> GetBusinessPartners
        ([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnerPaginatedHeaderQuery(searchRequest);

        var result = await _mediator.SendQueryAsync<GetBusinessPartnerPaginatedHeaderQuery,
            PaginatedResult<BusinessHeaderDTO>>(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("get-partner-details/{id}")]
    public async Task<IActionResult> GetBusinessPartnerDetailsById
        (Guid id, CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnerDetailsByIdQuery(id);

        var result = await _mediator.SendQueryAsync<GetBusinessPartnerDetailsByIdQuery,
            BusinessPartnerDetailsDTO>(query, cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("view-file/{id}")]
    public async Task<IActionResult> DownloadAttachedFile(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetFileNameByIdForBusinessPartnerQuery(id);

        var fileName = await _mediator.SendQueryAsync<GetFileNameByIdForBusinessPartnerQuery, string>
          (query, cancellationToken);

        return DownloadFile(fileName);
    }

    [HttpGet("generate-excel")]
    public async Task<IActionResult> GenerateExcel(
        [FromQuery] ExcelExportDTO excelExportDTO,
        CancellationToken cancellationToken)
    {
        var command = new GenerateExcelForBusinessPartnerCommand(excelExportDTO);

        var file = await _mediator.SendCommandAsync<GenerateExcelForBusinessPartnerCommand, byte[]>
          (command, cancellationToken);

        return File(
           file,
           "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
           "BusinessPartners.xlsx"
       );
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetBusinessPartnersCount(
        [FromQuery] GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery getNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery,
        CancellationToken cancellationToken)
    {
        var count = await _mediator.SendQueryAsync<GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery, CountDTO>
          (getNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery, cancellationToken);

        return Ok(count);
    }

    [HttpGet("countExpire")]
    public async Task<IActionResult> GetExpiredBusinessPartnersCount(
    CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnersExpirationQuery();

        var countExpire = await _mediator.SendQueryAsync<
            GetBusinessPartnersExpirationQuery,
            ExpiredCountLastHundredDaysDTO>
        (query, cancellationToken);

        return Ok(countExpire);
    }

    [HttpGet("get-expiring-soon")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    public async Task<IActionResult> GetBusinessPartnerExpiredSoon(
           CancellationToken cancellationToken)
    {
        var query = new GetBusinessPartnersThatExpireSoonQuery();

        var businessPartnerExpireSoon = await _mediator.SendQueryAsync<
            GetBusinessPartnersThatExpireSoonQuery,
            byte[]>
        (query, cancellationToken);

        return File(
           businessPartnerExpireSoon,
           "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
           "BusinessPartnersExpireSoon.xlsx"
       );
    }
    private IActionResult DownloadFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Filename is required.");

        var uploadsPath = Path.Combine(_environment.WebRootPath, "attachments");
        var fullPath = Path.Combine(uploadsPath, fileName);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Attachment file not found.");

        var fileBytes = System.IO.File.ReadAllBytes(fullPath);
        return File(fileBytes, "application/pdf", fileName);
    }
}