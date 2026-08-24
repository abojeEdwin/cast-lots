namespace ElectionSystem.Application.DTOs;

public record VoteResult(
    bool Success, 
    string Message
    );