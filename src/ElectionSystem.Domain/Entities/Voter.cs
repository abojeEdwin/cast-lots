using ElectionSystem.Domain.Enums;

namespace ElectionSystem.Domain.Entities;

public class Voter
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public Guid StateId { get; private set; }
    public State State { get; private set; } = null!;
    public RegistrationStatus RegistrationStatus { get; private set; }
    public Guid? PartyId { get; private set; } // nullable: voters can be independent
    public Party? Party { get; private set; }

    private Voter() { }

    public Voter(string firstName, string lastName, DateOnly dateOfBirth, State state)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));
        ArgumentNullException.ThrowIfNull(state);

        var age = DateTime.Today.Year - dateOfBirth.Year;
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Today.AddYears(-age)))
            age--;
        if (age < 18)
            throw new InvalidOperationException("Voter must be at least 18 years old to register.");

        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        State = state;
        StateId = state.Id;
        RegistrationStatus = RegistrationStatus.Pending;
    }

    public void Approve()
    {
        if (RegistrationStatus != RegistrationStatus.Pending)
            throw new InvalidOperationException("Only pending registrations can be approved.");
        RegistrationStatus = RegistrationStatus.Active;
    }

    public void Reject()
    {
        if (RegistrationStatus != RegistrationStatus.Pending)
            throw new InvalidOperationException("Only pending registrations can be rejected.");
        RegistrationStatus = RegistrationStatus.Rejected;
    }

    public void AffiliateWithParty(Party party)
    {
        ArgumentNullException.ThrowIfNull(party);
        PartyId = party.Id;
        Party = party;
    }
}