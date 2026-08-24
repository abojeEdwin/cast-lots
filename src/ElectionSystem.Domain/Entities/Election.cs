using ElectionSystem.Domain.Enums;

namespace ElectionSystem.Domain.Entities;

public class Election
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public DateOnly ElectionDate { get; private set; }
    public ElectionType Type { get; private set; }
    public bool IsOpen { get; private set; }

    private readonly List<Candidate> _candidates = new();
    public IReadOnlyCollection<Candidate> Candidates => _candidates.AsReadOnly();

    private Election() { }

    public Election(string title, DateOnly electionDate, ElectionType type)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Election title is required.", nameof(title));

        Id = Guid.NewGuid();
        Title = title;
        ElectionDate = electionDate;
        Type = type;
        IsOpen = false;
    }

    public void AddCandidate(Candidate candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        if (_candidates.Any(c => c.Id == candidate.Id))
            throw new InvalidOperationException("Candidate is already on this ballot.");
        _candidates.Add(candidate);
    }

    public void Open() => IsOpen = true;
    public void Close() => IsOpen = false;
}