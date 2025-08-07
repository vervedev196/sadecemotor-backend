using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities
{
    public class Claim : IEntity
    {
        public Guid ClaimId { get; protected set; }
        public string Name { get; protected set; }
        public string Value { get; protected set; }
        public string Description { get; protected set; }

        private Claim()
        {
        }

        public Claim(string name, string value, string description)
        {
            ClaimId = Guid.NewGuid();
            Name = name;
            Value = value;
            Description = description;
        }
    }
}
