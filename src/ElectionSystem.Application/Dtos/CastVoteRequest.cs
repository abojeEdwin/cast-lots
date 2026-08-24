namespace ElectionSystem.Application.DTOs;

public record CastVoteRequest(
    
    Guid VoterId, 
    Guid ElectionId, 
    Guid CandidateId
    
    );