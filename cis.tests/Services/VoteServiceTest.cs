using System.Security.Claims;
using cis.DTOs;
using cis.Models;
using cis.Models.Enums;
using cis.Repository;
using cis.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;

namespace cis.tests.Services;

public class VoteServiceTest
{
    private readonly VoteService _voteService;
    private readonly Mock<IVoteRepository> _voteRepository;
    private readonly Mock<IIdeaRepository> _ideaRepository;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessor;

    public VoteServiceTest()
    {
        _voteRepository = new Mock<IVoteRepository>();
        _ideaRepository = new Mock<IIdeaRepository>();
        _httpContextAccessor = new Mock<IHttpContextAccessor>();
        _voteService = new VoteService(_voteRepository.Object, _ideaRepository.Object, _httpContextAccessor.Object);
    }

    private void SetupUser(string userId)
    {
        var claims = new[] { new Claim("id", userId) };
        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };

        _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);
    }
    
        [Fact]
    public async Task GetVoteById_ShouldReturnVote_WhenVoteExists()
    {
        // Arrange
        var voteId = Guid.NewGuid();
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid();
        
        var existingVote = new Vote 
        { 
            Id = voteId, 
            UserId = userId, 
            IdeaId = ideaId, 
            Type = VoteType.UPVOTE,
            VotedAt = DateTime.UtcNow
        };

        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync(existingVote);

        // Act
        var result = await _voteService.GetVoteById(voteId.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(voteId);
        result.UserId.Should().Be(userId);
        result.IdeaId.Should().Be(ideaId);
        result.Type.Should().Be(VoteType.UPVOTE);
        
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(voteId), Times.Once);
    }

    [Fact]
    public async Task GetVoteById_ShouldThrowArgumentException_WhenVoteIdIsInvalid()
    {
        // Arrange
        var invalidVoteId = "invalid-vote-id";

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVoteById(invalidVoteId));
        exception.Message.Should().Be("Invalid vote id.");
        
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetVoteById_ShouldThrowKeyNotFoundException_WhenVoteDoesNotExist()
    {
        // Arrange
        var voteId = Guid.NewGuid();
        
        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync((Vote)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _voteService.GetVoteById(voteId.ToString()));
        exception.Message.Should().Be("Vote not found.");
        
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(voteId), Times.Once);
    }

    // Testes para GetVotesByUser
    [Fact]
    public async Task GetVotesByUser_ShouldReturnVoteResponseDtos_WhenUserHasVotes()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var ideaId1 = Guid.NewGuid();
        var ideaId2 = Guid.NewGuid();
        
        var votes = new List<Vote>
        {
            new Vote 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId.ToString(), 
                IdeaId = ideaId1, 
                Type = VoteType.UPVOTE,
                VotedAt = DateTime.UtcNow 
            },
            new Vote 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId.ToString(), 
                IdeaId = ideaId2, 
                Type = VoteType.DOWNVOTE,
                VotedAt = DateTime.UtcNow 
            }
        };

        _voteRepository.Setup(repo => repo.GetVotesByUserIdAsync(userId)).ReturnsAsync(votes);

        // Act
        var result = await _voteService.GetVotesByUser(userId.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        
        var resultList = result.ToList();
        resultList[0].Type.Should().Be(VoteType.UPVOTE);
        resultList[1].Type.Should().Be(VoteType.DOWNVOTE);
        
        _voteRepository.Verify(repo => repo.GetVotesByUserIdAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetVotesByUser_ShouldReturnEmptyList_WhenUserHasNoVotes()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var emptyVotes = new List<Vote>();

        _voteRepository.Setup(repo => repo.GetVotesByUserIdAsync(userId)).ReturnsAsync(emptyVotes);

        // Act
        var result = await _voteService.GetVotesByUser(userId.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
        
        _voteRepository.Verify(repo => repo.GetVotesByUserIdAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetVotesByUser_ShouldThrowArgumentException_WhenUserIdIsInvalid()
    {
        // Arrange
        var invalidUserId = "invalid-user-id";

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByUser(invalidUserId));
        exception.Message.Should().Be("Invalid user id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByUserIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetVotesByUser_ShouldThrowArgumentException_WhenUserIdIsNull()
    {
        // Arrange
        string nullUserId = null;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByUser(nullUserId));
        exception.Message.Should().Be("Invalid user id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByUserIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetVotesByUser_ShouldThrowArgumentException_WhenUserIdIsEmpty()
    {
        // Arrange
        var emptyUserId = string.Empty;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByUser(emptyUserId));
        exception.Message.Should().Be("Invalid user id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByUserIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    // Testes para GetVotesByIdea
    [Fact]
    public async Task GetVotesByIdea_ShouldReturnVoteResponseDtos_WhenIdeaHasVotes()
    {
        // Arrange
        var ideaId = Guid.NewGuid();
        var userId1 = Guid.NewGuid().ToString();
        var userId2 = Guid.NewGuid().ToString();
        
        var votes = new List<Vote>
        {
            new Vote 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId1, 
                IdeaId = ideaId, 
                Type = VoteType.UPVOTE,
                VotedAt = DateTime.UtcNow 
            },
            new Vote 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId2, 
                IdeaId = ideaId, 
                Type = VoteType.DOWNVOTE,
                VotedAt = DateTime.UtcNow 
            }
        };

        _voteRepository.Setup(repo => repo.GetVotesByIdeaIdAsync(ideaId)).ReturnsAsync(votes);

        // Act
        var result = await _voteService.GetVotesByIdea(ideaId.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        
        var resultList = result.ToList();
        resultList[0].Type.Should().Be(VoteType.UPVOTE);
        resultList[1].Type.Should().Be(VoteType.DOWNVOTE);
        
        _voteRepository.Verify(repo => repo.GetVotesByIdeaIdAsync(ideaId), Times.Once);
    }

    [Fact]
    public async Task GetVotesByIdea_ShouldReturnEmptyList_WhenIdeaHasNoVotes()
    {
        // Arrange
        var ideaId = Guid.NewGuid();
        var emptyVotes = new List<Vote>();

        _voteRepository.Setup(repo => repo.GetVotesByIdeaIdAsync(ideaId)).ReturnsAsync(emptyVotes);

        // Act
        var result = await _voteService.GetVotesByIdea(ideaId.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
        
        _voteRepository.Verify(repo => repo.GetVotesByIdeaIdAsync(ideaId), Times.Once);
    }

    [Fact]
    public async Task GetVotesByIdea_ShouldThrowArgumentException_WhenIdeaIdIsInvalid()
    {
        // Arrange
        var invalidIdeaId = "invalid-idea-id";

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByIdea(invalidIdeaId));
        exception.Message.Should().Be("Invalid idea id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByIdeaIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetVotesByIdea_ShouldThrowArgumentException_WhenIdeaIdIsNull()
    {
        // Arrange
        string nullIdeaId = null;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByIdea(nullIdeaId));
        exception.Message.Should().Be("Invalid idea id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByIdeaIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetVotesByIdea_ShouldThrowArgumentException_WhenIdeaIdIsEmpty()
    {
        // Arrange
        var emptyIdeaId = string.Empty;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.GetVotesByIdea(emptyIdeaId));
        exception.Message.Should().Be("Invalid idea id.");
        
        _voteRepository.Verify(repo => repo.GetVotesByIdeaIdAsync(It.IsAny<Guid>()), Times.Never);
    }


    [Fact]
    public async Task CreateVote_ShouldThrowUnauthorizedAccessException_WhenUserIsNotAuthenticated()
    {
        // Arrange
        var voteDto = new VoteDto(Guid.NewGuid().ToString(), "UPVOTE");
        _httpContextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext { User = null });

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _voteService.CreateVote(voteDto));
    }

    [Fact]
    public async Task CreateVote_ShouldThrowArgumentException_WhenIdeaIdIsInvalid()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        SetupUser(userId);
        var voteDto = new VoteDto("invalid-guid", "UPVOTE");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _voteService.CreateVote(voteDto));
        exception.Message.Should().Be("Invalid idea id.");
    }

    [Fact]
    public async Task CreateVote_ShouldThrowKeyNotFoundException_WhenIdeaDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        SetupUser(userId);
        
        var ideaId = Guid.NewGuid();
        var voteDto = new VoteDto(ideaId.ToString(), "UPVOTE");
        
        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(ideaId)).ReturnsAsync((Idea)null);

        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _voteService.CreateVote(voteDto));
        
        // Assert
        exception.Message.Should().Be($"Idea with id {voteDto.IdeaId} does not exist.");
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(ideaId), Times.Once);
        _voteRepository.Verify(repo => repo.AddVoteAsync(It.IsAny<Vote>()), Times.Never);
    }
    
    [Fact]
    public async Task UpdateVote_ShouldReturnUpdatedVote_WhenInputIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var voteId = Guid.NewGuid();
        SetupUser(userId);

        var existingVote = new Vote { Id = voteId, UserId = userId, Type = VoteType.UPVOTE };
        var updateDto = new UpdateVoteDto("DOWNVOTE");

        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync(existingVote);
        _voteRepository.Setup(repo => repo.UpdateVoteAsync(It.IsAny<Vote>())).ReturnsAsync((Vote v) => v);

        // Act
        var result = await _voteService.UpdateVote(voteId.ToString(), updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be(VoteType.DOWNVOTE);
        
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(voteId), Times.Once);
        _voteRepository.Verify(repo => repo.UpdateVoteAsync(It.Is<Vote>(v => v.Type == VoteType.DOWNVOTE)), Times.Once);
    }

    [Fact]
    public async Task UpdateVote_ShouldThrowUnauthorizedAccessException_WhenUserIsNotTheOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid().ToString();
        var requesterId = Guid.NewGuid().ToString();
        var voteId = Guid.NewGuid();
        SetupUser(requesterId);

        var existingVote = new Vote { Id = voteId, UserId = ownerId };
        var updateDto = new UpdateVoteDto("DOWNVOTE");

        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync(existingVote);
        
        // Act
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _voteService.UpdateVote(voteId.ToString(), updateDto));
        
        // Assert
        exception.Message.Should().Be("You can only update your own votes.");
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(voteId), Times.Once);
        _voteRepository.Verify(repo => repo.UpdateVoteAsync(It.IsAny<Vote>()), Times.Never);
    }
    
    [Fact]
    public async Task DeleteVote_ShouldReturnTrue_WhenDeletionIsSuccessful()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var voteId = Guid.NewGuid();
        SetupUser(userId);
        
        var existingVote = new Vote { Id = voteId, UserId = userId };
        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync(existingVote);
        _voteRepository.Setup(repo => repo.DeleteVoteAsync(voteId)).ReturnsAsync(true);
        
        // Act
        var result = await _voteService.DeleteVote(voteId.ToString());
        
        // Assert
        result.Should().BeTrue();
        _voteRepository.Verify(repo => repo.GetVoteByIdAsync(voteId), Times.Once);
        _voteRepository.Verify(repo => repo.DeleteVoteAsync(voteId), Times.Once);
    }
    
    [Fact]
    public async Task DeleteVote_ShouldThrowKeyNotFoundException_WhenVoteDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var voteId = Guid.NewGuid();
        SetupUser(userId);
        
        _voteRepository.Setup(repo => repo.GetVoteByIdAsync(voteId)).ReturnsAsync((Vote)null);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _voteService.DeleteVote(voteId.ToString()));
        exception.Message.Should().Be("Vote not found.");
    }
}