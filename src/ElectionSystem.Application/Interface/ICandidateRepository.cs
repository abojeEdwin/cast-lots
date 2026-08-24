using ElectionSystem.Domain.Entities;

namespace ElectionSystem.Application.Interfaces;

public interface ICandidateRepository
{
    Task<Candidate?> GetByIdAsync(Guid id);
}