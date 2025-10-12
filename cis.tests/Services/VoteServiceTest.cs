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