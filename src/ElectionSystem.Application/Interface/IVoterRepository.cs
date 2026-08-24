using ElectionSystem.Domain.Entities;

namespace ElectionSystem.Application.Interfaces;


public interface IVoterRepository
{
    Task<Voter?> GetByIdAsync(Guid id);
    Task AddAsync(Voter voter);
    Task SaveChangesAsync();
}