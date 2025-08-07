using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataForms.Search;

public class SearchMetadataFormsRequest : IRequest<PagedResponse<SearchMetadataFormsResponse>>
{
    public Guid? CategoryId { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public MetadataFormType? FormType { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}