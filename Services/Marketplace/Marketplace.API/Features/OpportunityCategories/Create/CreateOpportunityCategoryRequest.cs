using MediatR;
using Marketplace.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.Create
{
    public class CreateOpportunityCategoryRequest : IRequest<Response<CreateOpportunityCategoryResponse>>
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public IFormFile? Image { get; set; }
        public IFormFile? MobileImage { get; set; }
        public IFormFile? Icon { get; set; }
        public bool IsComingSoon { get; set; }
        public int? Order { get; set; }
        public bool ShowOnHomepage { get; set; }
        public StatusType StatusType {  get; set; }
        public CategoryType? CategoryType { get; set; }
        public Guid? ParentId { get; set; }
        [JsonIgnore] internal string CreatedBy { get; set; }
    }
}
