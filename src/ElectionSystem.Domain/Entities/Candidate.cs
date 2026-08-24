namespace ElectionSystem.Domain.Entities;

public class Candidate
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Guid PartyId { get; private set; }
    public Party Party { get; private set; } = null!; // navigation property
    public DateTime CreatedAt { get; private set; }

    private Candidate() { }

    public Candidate(string firstName, string lastName, Party party)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));
        ArgumentNullException.ThrowIfNull(party);

        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Party = party;
        PartyId = party.Id;
    }

    public string FullName => $"{FirstName} {LastName}";
}