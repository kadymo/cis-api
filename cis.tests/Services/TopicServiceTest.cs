using System.Security.Claims;
using cis.DTOs;
using cis.Models;
using cis.Repository;
using cis.Services;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Http;

namespace cis.tests.Services;


public class TopicServiceTest
{
    private readonly TopicService _topicService;
    private readonly Mock<ITopicRepository> _topicRepository;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessor;
    
    public TopicServiceTest()
    {
        _topicRepository = new Mock<ITopicRepository>();
        _httpContextAccessor = new Mock<IHttpContextAccessor>();
        _topicService = new TopicService(_topicRepository.Object, _httpContextAccessor.Object);
    }
    
    [Fact]
    public async void CreateTopic_ShouldReturnCreatedTopic_WhenInputIsValid()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: "Topic 1 Title", description: "Topic 1 Description");
        var savedTopic = new Topic { Id = Guid.NewGuid(), UserId = userId, Title = topicDto.title, Description = topicDto.description };
        var expectedTopicDto = new TopicDto(title: savedTopic.Title, description: savedTopic.Description);

        _topicRepository.Setup(repo => repo.ExistsTopicByTitleAsync(topicDto.title)).ReturnsAsync(false);
        _topicRepository.Setup(repo => repo.AddTopicAsync(It.IsAny<Topic>())).ReturnsAsync(savedTopic);
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        
        // Act
        var resultDto = await _topicService.CreateTopic(topicDto);
        
        // Assert
        resultDto.Id.Should().Be(savedTopic.Id);
        resultDto.UserId.Should().Be(userId);
        resultDto.Title.Should().Be(expectedTopicDto.title);
        resultDto.Description.Should().Be(expectedTopicDto.description);
        
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Once);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Once);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.Is<Topic>(t => 
            t.UserId == userId &&
            t.Title == topicDto.title &&
            t.Description == topicDto.description)), Times.Once);
    }

    [Fact]
    public async void CreateTopic_ShouldThrowArgumentException_WhenTopicTitleExists()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: "Topic 1 Title", description: "Topic 1 Description");

        _topicRepository.Setup(repo => repo.ExistsTopicByTitleAsync(topicDto.title)).ReturnsAsync(true);

        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.CreateTopic(topicDto)
        );

        exception.Message.Should().Be("Topic with this title already exists.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Once);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void CreateTopic_ShouldThrowArgumentException_WhenTopicTitleIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: null, description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.CreateTopic(topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Never);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void CreateTopic_ShouldThrowArgumentException_WhenTopicTitleIsEmpty()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: "", description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.CreateTopic(topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Never);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void CreateTopic_ShouldThrowArgumentException_WhenTopicDescriptionIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: "Topic 1 Title", description: null);
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.CreateTopic(topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Never);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void CreateTopic_ShouldThrowArgumentException_WhenTopicDescriptionIsEmpty()
    {
        var userId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicDto(title: "Topic 1 Title", description: "");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.CreateTopic(topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(topicDto.title), Times.Never);
        _topicRepository.Verify(repo => repo.AddTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
}