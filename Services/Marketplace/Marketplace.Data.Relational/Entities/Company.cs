using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Entities
{
    public class Company : Entity
    {
        public Guid CompanyId { get; protected set; }
        public string Name { get; protected set; }
        public string? ImageUrl { get; protected set; }
        public StatusType StatusType { get; protected set; }
        public string? Address { get; protected set; }
        public Guid? CityId { get; protected set; }
        public Guid? TownId { get; protected set; }
        public double? Latitude { get; protected set; }
        public double? Longitude { get; protected set; }

        public virtual ICollection<OpportunityCategoryCampaign> OpportunityCategoryCampaigns { get; protected set; }
        
        public virtual City? City { get; protected set; }
        public virtual Town? Town { get; protected set; }

        private Company()
        {
        }

        public Company(string name, string? imageUrl, StatusType statusType, string? address, double? latitude, double? longitude, string createdBy)
        {
            CompanyId = Guid.NewGuid();
            Name = name;
            ImageUrl = imageUrl;
            StatusType = statusType;
            Address = address;
            Latitude = latitude;
            Longitude = longitude;

            CreatedBy = createdBy;
            CreatedUtc = DateTime.UtcNow;
        }
        
        public void AddLocations(Guid cityId, Guid? townId)
        {
            CityId = cityId;
            TownId = townId;
        }

        public void UpdateLocations(Guid cityId, Guid? townId, string modifiedBy)
        {
            CityId = cityId;
            TownId = townId;
            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }

        public void Update(string name, string? address, double? latitude,
            double? longitude, string modifiedBy)
        {
            Name = name;
            Address = address;
            Latitude = latitude;
            Longitude = longitude;

            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }

        public void Delete(string deletedBy)
        {
            DeletedBy = deletedBy;
            DeletedUtc = DateTime.UtcNow;
        }

        public void ChangeImageUrl(string? imageUrl, string modifiedBy)
        {
            ImageUrl = imageUrl;

            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }

        public void ChangeStatusType(StatusType statusType, string modifiedBy)
        {
            StatusType = statusType;
        }

        public void Active(string modifiedBy)
        {
            StatusType = StatusType.Active;
            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }

        public void Deactivate(string modifiedBy)
        {
            StatusType = StatusType.Passive;
            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }
    }
}