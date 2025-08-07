using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities
{
    public class NotAllowedUserName : Entity
    {
        public Guid NotAllowedUserNameId { get; protected set; }
        public string UserName { get; protected set; }

        private NotAllowedUserName()
        {
        }

        public NotAllowedUserName(string userName, string createdBy)
        {
            NotAllowedUserNameId = Guid.NewGuid();
            UserName = userName;

            CreatedBy = createdBy;
            CreatedUtc = DateTime.UtcNow;
        }
    }
}
