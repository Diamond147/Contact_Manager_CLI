namespace Domain.Entities.Contact
{
    public sealed class Contact
    {
        //init means property can only be set when the object is created, not later. This makes the object immutable after creation (safer and cleaner).
        public Guid Id { get; init; } = Guid.NewGuid();
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Phone { get; init; } = string.Empty;

        public override string ToString() =>
            $"{Id} | {FirstName} {LastName} | Email: {Email} | Phone: {Phone}";
        // $ symbol = string interpolation  - allows embedding variable values inside a string.
    }
}
