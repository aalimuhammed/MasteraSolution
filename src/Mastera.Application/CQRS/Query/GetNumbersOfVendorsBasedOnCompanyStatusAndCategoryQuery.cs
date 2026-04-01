using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query
{
    public record GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery
        (string? companyCode, 
        string? category , 
        string? status ) 
        : IQueryRequest<CountDTO>;
}