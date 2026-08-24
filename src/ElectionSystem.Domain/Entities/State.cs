namespace ElectionSystem.Domain.Entities;

public class State
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Abbreviation { get; private set; } // e.g. "CA", "TX"
    public int ElectoralVotes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private State() { }

    public State(string name, string abbreviation, int electoralVotes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("State name is required.", nameof(name));
        if (electoralVotes <= 0)
            throw new ArgumentException("Electoral votes must be positive.", nameof(electoralVotes));

        Id = Guid.NewGuid();
        Name = name;
        Abbreviation = abbreviation;
        ElectoralVotes = electoralVotes;
    }
}