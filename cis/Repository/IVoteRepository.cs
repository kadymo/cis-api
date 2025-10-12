using cis.Models;
using cis.Models.Enums;

namespace cis.Repository;

public interface IVoteRepository
{
    Task<Vote> GetVoteByIdAsync(Guid id);
    Task<IEnumerable<Vote>> GetVotesByIdeaIdAsync(Guid ideaId);
    Task<IEnumerable<Vote>> GetVotesByUserIdAsync(Guid userId);
    Task<Vote> AddVoteAsync(Vote vote);
    Task<Vote> UpdateVoteAsync(Vote vote);
    Task<bool> DeleteVoteAsync(Guid voteId);
}