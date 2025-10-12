using cis.Models.Enums;

namespace cis.DTOs;

public record VoteDto(string IdeaId, string Type);
public record UpdateVoteDto(string Type);
public record VoteResponseDto(string Id, string IdeaId, VoteType Type, DateTime VotedAt);