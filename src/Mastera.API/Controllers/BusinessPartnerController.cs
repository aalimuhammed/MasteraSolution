using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Query;
using Mastera.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mastera.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessPartnerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BusinessPartnerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBusinessPartnerDetailsById(Guid id , CancellationToken cancellationToken)
        {
            var query = new GetBusinessPartnerDetailsByIdQuery(id);
            var result = await _mediator.SendQueryAsync<GetBusinessPartnerDetailsByIdQuery, BusinessPartnerDetailsDTO>(query , cancellationToken);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
