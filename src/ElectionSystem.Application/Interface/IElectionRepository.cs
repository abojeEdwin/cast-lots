using ElectionSystem.Domain.Entities;

namespace ElectionSystem.Application.Interfaces;

public interface IElectionRepository
{
    Task<Election?> GetByIdAsync(Guid id);
    Task<Election?> GetByIdWithCandidatesAsync(Guid id);
}