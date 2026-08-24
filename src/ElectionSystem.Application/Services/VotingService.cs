using ElectionSystem.Application.DTOs;
using ElectionSystem.Application.Interfaces;
using ElectionSystem.Domain.Entities;

namespace ElectionSystem.Application.Services;

public class VotingService
{
    private readonly IVoterRepository _voterRepository;
    private readonly IElectionRepository _electionRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IVoteRepository _voteRepository;

    public VotingService(
        IVoterRepository voterRepository,
        IElectionRepository electionRepository,
        ICandidateRepository candidateRepository,
        IVoteRepository voteRepository)
    {
        _voterRepository = voterRepository;
        _electionRepository = electionRepository;
        _candidateRepository = candidateRepository;
        _voteRepository = voteRepository;
    }

    public async Task<VoteResult> CastVoteAsync(CastVoteRequest request)
    {
        var voter = await _voterRepository.GetByIdAsync(request.VoterId);
        if (voter is null)
            return new VoteResult(false, "Voter not found.");

        var election = await _electionRepository.GetByIdWithCandidatesAsync(request.ElectionId);
        if (election is null)
            return new VoteResult(false, "Election not found.");

        var candidate = await _candidateRepository.GetByIdAsync(request.CandidateId);
        if (candidate is null)
            return new VoteResult(false, "Candidate not found.");

        var alreadyVoted = await _voteRepository.ExistsAsync(voter.Id, election.Id);
        if (alreadyVoted)
            return new VoteResult(false, "Voter has already cast a vote in this election.");

        try
        {
            var vote = new Vote(voter, election, candidate);
            await _voteRepository.AddAsync(vote);
            await _voteRepository.SaveChangesAsync();
            return new VoteResult(true, "Vote cast successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return new VoteResult(false, ex.Message);
        }
    }
}