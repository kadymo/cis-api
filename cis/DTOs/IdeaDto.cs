namespace cis.DTOs;

public record IdeaDto(string TopicId, string Title, string Description);
public record UpdateIdeaDto(string Title, string Description);

public record IdeaResponseDto(
    string Id,
    Guid TopicId,
    string UserId,
    string Title,
    string Description,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdateAt,
    int VoteCount
);

