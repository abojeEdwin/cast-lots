namespace ElectionSystem.Domain.Entities;

public class Vote
{
    public Guid Id { get; private set; }
    public Guid VoterId { get; private set; }
    public Guid ElectionId { get; private set; }
    public Guid CandidateId { get; private set; }
    public DateTime CastAt { get; private set; }

    private Vote() { }

    public Vote(Voter voter, Election election, Candidate candidate)
    {
        ArgumentNullException.ThrowIfNull(voter);
        ArgumentNullException.ThrowIfNull(election);
        ArgumentNullException.ThrowIfNull(candidate);

        if (voter.RegistrationStatus != Enums.RegistrationStatus.Active)
            throw new InvalidOperationException("Only actively registered voters may cast a vote.");

        if (!election.IsOpen)
            throw new InvalidOperationException("This election is not currently open for voting.");

        if (!election.Candidates.Any(c => c.Id == candidate.Id))
            throw new InvalidOperationException("This candidate is not on the ballot for this election.");

        Id = Guid.NewGuid();
        VoterId = voter.Id;
        ElectionId = election.Id;
        CandidateId = candidate.Id;
        CastAt = DateTime.UtcNow;
    }
}