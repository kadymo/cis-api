using System.Security.Claims;
using cis.DTOs;
using cis.Models;
using cis.Repository;
using cis.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;

namespace cis.tests.Services;

public class IdeaServiceTest
{
    private readonly IdeaService _ideaService;
    private readonly Mock<IIdeaRepository> _ideaRepository;
    private readonly Mock<ITopicRepository> _topicRepository;
    private readonly Mock<IVoteRepository> _voteRepository;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessor;
    
    public IdeaServiceTest()
    {
        _ideaRepository = new Mock<IIdeaRepository>();
        _topicRepository = new Mock<ITopicRepository>();
        _voteRepository = new Mock<IVoteRepository>();
        _httpContextAccessor = new Mock<IHttpContextAccessor>();
        _ideaService = new IdeaService(_ideaRepository.Object, _topicRepository.Object, _voteRepository.Object, _httpContextAccessor.Object);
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
    public async void GetIdeasByUser_ShouldThrowArgumentException_WhenUserIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var invalidUserId = "invalid-user-id";
    
        // Arrange
        SetupUser(userId);
    
        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.GetIdeasByUser(invalidUserId)
        );

        exception.Message.Should().Be("Invalid user id.");
    
        // Assert
        _ideaRepository.Verify(repo => repo.GetIdeasByUserIdAsync(It.IsAny<string>()), Times.Never);
    }
    
    [Fact]
    public async void GetIdeasByUser_ShouldThrowArgumentException_WhenUserIdIsNull()
    {
        var userId = Guid.NewGuid().ToString();
    
        // Arrange
        SetupUser(userId);
    
        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.GetIdeasByUser(null)
        );

        exception.Message.Should().Be("Invalid user id.");
    
        // Assert
        _ideaRepository.Verify(repo => repo.GetIdeasByUserIdAsync(It.IsAny<string>()), Times.Never);
    }
    
    [Fact]
    public async void GetIdeasByTopic_ShouldThrowArgumentException_WhenTopicIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var invalidTopicId = "invalid-topic-id";
    
        // Arrange
        SetupUser(userId);
    
        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.GetIdeasByTopic(invalidTopicId)
        );

        exception.Message.Should().Be("Invalid topic id.");
    
        // Assert
        _ideaRepository.Verify(repo => repo.GetIdeasByTopicIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    
    [Fact]
    public async void GetIdeasByTopic_ShouldThrowArgumentException_WhenTopicIdIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.GetIdeasByTopic(null)
        );

        exception.Message.Should().Be("Invalid topic id.");
        
        // Assert
        _ideaRepository.Verify(repo => repo.GetIdeasByTopicIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenIdeaTitleIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var ideaDto = new IdeaDto(topicId, null, "Idea 1 Description");
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Idea title is required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenIdeaDescriptionIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var ideaDto = new IdeaDto(topicId,"Idea 1 Title", null);
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Idea description is required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenTopicIdIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var ideaDto = new IdeaDto(null, "Idea 1 Title", "Idea 1 Description");
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Topic id is required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenTopicIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = "invalid-topic-id";
        
        // Arrange
        var ideaDto = new IdeaDto(topicId,"Idea 1 Title", "Idea 1 Description");
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Invalid topic id format.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowKeyNotFoundException_WhenTopicIdNotFound()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var ideaDto = new IdeaDto(topicId,"Idea 1 Title", "Idea 1 Description");
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Topic)null);
        
        SetupUser(userId);
        
        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be($"Topic with id {ideaDto.TopicId} does not exist.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenIdeaTitleExceedLimit()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        var longIdeaTitle = new string('a', 256);
        
        // Arrange
        var ideaDto = new IdeaDto(topicId.ToString(), longIdeaTitle, "Idea 1 Description");
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = topicId, UserId = userId, Title = "Topic 1 Title", Description = "Topic 1 Description"});
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Title cannot exceed 200 characters.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldThrowArgumentException_WhenIdeaDescriptionExceedLimit()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        var longIdeaDescription = new string('a', 2056);
        
        // Arrange
        var ideaDto = new IdeaDto(topicId.ToString(), "Idea 1 Title", longIdeaDescription);
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = topicId, UserId = userId, Title = "Topic 1 Title", Description = "Topic 1 Description"});
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.CreateIdea(ideaDto)
        );

        exception.Message.Should().Be("Description cannot exceed 2000 characters.");
        
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Never);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void CreateIdea_ShouldReturnCreatedIdea_WhenInputIsValid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        // Arrange
        var ideaDto = new IdeaDto(topicId.ToString(), "Idea 1 Title", "Idea 1 Description");
        var createdIdea = new Idea { Id = Guid.NewGuid(), TopicId = topicId, UserId = userId, Title = ideaDto.Title, Description = ideaDto.Description, Votes = new List<Vote>()};
        
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = topicId, UserId = userId, Title = "Topic 1 Title", Description = "Topic 1 Description"});
        _ideaRepository.Setup(repo => repo.AddIdeaAsync(It.IsAny<Idea>())).ReturnsAsync(createdIdea);
        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>())).ReturnsAsync(createdIdea);
        
        SetupUser(userId);

        // Act
        var result = await _ideaService.CreateIdea(ideaDto);
        
        // Assert
        
        result.Id.Should().Be(createdIdea.Id.ToString());
        result.UserId.Should().Be(createdIdea.UserId);
        result.Title.Should().Be(createdIdea.Title);
        result.Description.Should().Be(createdIdea.Description);
        
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.IsAny<Idea>()), Times.Once);
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.AddIdeaAsync(It.Is<Idea>(t => 
            t.UserId == userId &&
            t.Title == ideaDto.Title &&
            t.Description == ideaDto.Description)), Times.Once);
    }
    
    [Fact]
    public async void UpdateIdea_ShouldReturnUpdatedIdea_WhenInputIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid();
        SetupUser(userId);

        var updateDto = new UpdateIdeaDto("Updated Title", "Updated Description");
        var existingIdea = new Idea { Id = ideaId, UserId = userId, Title = "Old Title", Description = "Old Desc", Votes = new List<Vote>()};

        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(ideaId)).ReturnsAsync(existingIdea);
        _ideaRepository.Setup(repo => repo.UpdateIdeaAsync(It.IsAny<Idea>())).ReturnsAsync((Idea idea) => idea);

        // Act
        var result = await _ideaService.UpdateIdea(ideaId.ToString(), updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Updated Description");
        _ideaRepository.Verify(repo => repo.UpdateIdeaAsync(It.Is<Idea>(i => i.Title == updateDto.Title)), Times.Once);
    }
    
        [Fact]
    public async void UpdateIdea_ShouldThrowUnauthorizedAccessException_WhenUserIsNotOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid().ToString();
        var requesterId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid();
        SetupUser(requesterId);

        var updateDto = new UpdateIdeaDto("Updated Title", "Updated Description");
        var existingIdea = new Idea { Id = ideaId, UserId = ownerId };

        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(ideaId)).ReturnsAsync(existingIdea);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _ideaService.UpdateIdea(ideaId.ToString(), updateDto));
        exception.Message.Should().Be("You can only update your own ideas.");
    }
    
    [Fact]
    public async void UpdateIdea_ShouldThrowArgumentException_WhenIdeaTitleExceedLimit()
    {
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        var longIdeaTitle = new string('a', 256);
        
        // Arrange
        var ideaDto = new UpdateIdeaDto(longIdeaTitle, "Idea 1 Description");
        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Idea { Id = topicId, TopicId = topicId, UserId = userId, Title = "Topic 1 Title", Description = "Topic 1 Description"});
        
        SetupUser(userId);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ideaService.UpdateIdea(ideaId, ideaDto)
        );

        exception.Message.Should().Be("Title cannot exceed 200 characters.");
        
        // Assert
        _ideaRepository.Verify(repo => repo.GetIdeaByIdAsync(It.IsAny<Guid>()), Times.Once);
        _ideaRepository.Verify(repo => repo.UpdateIdeaAsync(It.IsAny<Idea>()), Times.Never);
    }

    [Fact]
    public async void DeleteIdea_ShouldReturnTrue_WhenIdeaIsDeletedSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid();
        SetupUser(userId);

        var existingIdea = new Idea { Id = ideaId, UserId = userId };

        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(ideaId)).ReturnsAsync(existingIdea);
        _ideaRepository.Setup(repo => repo.DeleteIdeaAsync(ideaId)).ReturnsAsync(true);

        // Act
        var result = await _ideaService.DeleteIdea(ideaId.ToString());

        // Assert
        result.Should().BeTrue();
        _ideaRepository.Verify(repo => repo.DeleteIdeaAsync(ideaId), Times.Once);
    }

    [Fact]
    public async void DeleteIdea_ShouldThrowKeyNotFoundException_WhenIdeaDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid();
        SetupUser(userId);

        _ideaRepository.Setup(repo => repo.GetIdeaByIdAsync(ideaId)).ReturnsAsync((Idea)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _ideaService.DeleteIdea(ideaId.ToString()));
        exception.Message.Should().Be("Idea not found.");
    }
}