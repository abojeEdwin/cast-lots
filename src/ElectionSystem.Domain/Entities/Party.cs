namespace ElectionSystem.Domain.Entities;

public class Party
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Abbreviation { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Party() { } // required by EF Core later, keep private

    public Party(string name, string abbreviation)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Party name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(abbreviation))
            throw new ArgumentException("Party abbreviation is required.", nameof(abbreviation));

        Id = Guid.NewGuid();
        Name = name;
        Abbreviation = abbreviation;
    }
}