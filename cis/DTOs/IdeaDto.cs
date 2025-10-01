namespace cis.DTOs;

public record IdeaDto(string TopicId, string Title, string Description);

public record IdeaResponseDto(
    Guid Id,
    string TopicId,
    string UserId,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdateAt
);

