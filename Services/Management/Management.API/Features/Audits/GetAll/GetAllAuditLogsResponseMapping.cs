using AutoMapper;
using Management.Data.ElasticSearch.Entities;

namespace Management.API.Features.Audits.GetAll;

public class GetAllAuditLogsResponseMapping : Profile
{
    public GetAllAuditLogsResponseMapping()
    {
        CreateMap<AuditLog, GetAllAuditLogsResponse>()
            .ReverseMap();
    }
}