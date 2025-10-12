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
    
    private void SetupUser(string userId)
    {
        var claims = new[] { new Claim("id", userId) };
        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };

        _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);
    }
    
    [Fact]
    public async void GetTopicById_ShouldReturnTopic_WhenTopicExists()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
    
        // Arrange
        var existingTopic = new Topic 
        { 
            Id = topicId, 
            UserId = userId, 
            Title = "Test Topic Title", 
            Description = "Test Topic Description" 
        };

        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(topicId)).ReturnsAsync(existingTopic);
    
        SetupUser(userId);
    
        // Act
        var result = await _topicService.GetTopicById(topicId.ToString());
    
        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(topicId);
        result.UserId.Should().Be(userId);
        result.Title.Should().Be(existingTopic.Title);
        result.Description.Should().Be(existingTopic.Description);
    
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(topicId), Times.Once);
    }

    [Fact]
    public async void GetTopicById_ShouldThrowArgumentException_WhenTopicIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var invalidTopicId = "invalid-topic-id";
    
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
    
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
    
        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.GetTopicById(invalidTopicId)
        );

        exception.Message.Should().Be("Invalid topic id.");
    
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async void GetTopicById_ShouldThrowKeyNotFoundException_WhenTopicNotFound()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
    
        // Arrange
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(topicId)).ReturnsAsync((Topic)null);
    
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
    
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
    
        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _topicService.GetTopicById(topicId.ToString())
        );

        exception.Message.Should().Be("Topic not found.");
    
        // Assert
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(topicId), Times.Once);
    }

    [Fact]
    public async void GetAllTopics_ShouldReturnAllTopics_WhenTopicsExist()
    {
        var userId = Guid.NewGuid().ToString();
    
        // Arrange
        var topics = new List<Topic>
        {
            new Topic 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId, 
                Title = "Topic 1 Title", 
                Description = "Topic 1 Description" 
            },
            new Topic 
            { 
                Id = Guid.NewGuid(), 
                UserId = Guid.NewGuid().ToString(), 
                Title = "Topic 2 Title", 
                Description = "Topic 2 Description" 
            },
            new Topic 
            { 
                Id = Guid.NewGuid(), 
                UserId = userId, 
                Title = "Topic 3 Title", 
                Description = "Topic 3 Description" 
            }
        };

        _topicRepository.Setup(repo => repo.GetAllTopicsAsync()).ReturnsAsync(topics);
    
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
    
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
    
        // Act
        var result = await _topicService.GetAllTopics();
    
        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().BeEquivalentTo(topics);
    
        _topicRepository.Verify(repo => repo.GetAllTopicsAsync(), Times.Once);
    }

    [Fact]
    public async void GetAllTopics_ShouldReturnEmptyList_WhenNoTopicsExist()
    {
        var userId = Guid.NewGuid().ToString();
    
        // Arrange
        var emptyTopicsList = new List<Topic>();

        _topicRepository.Setup(repo => repo.GetAllTopicsAsync()).ReturnsAsync(emptyTopicsList);
    
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
    
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
    
        // Act
        var result = await _topicService.GetAllTopics();
    
        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    
        _topicRepository.Verify(repo => repo.GetAllTopicsAsync(), Times.Once);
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
    
    [Fact]
    public async void UpdateTopic_ShouldReturnUpdatedTopic_WhenInputIsValid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title Updated", description: "Topic 1 Description Updated");
        var existingTopic = new Topic { Id = Guid.NewGuid(), UserId = userId, Title = "Topic 1 Title", Description = "Topic 1 Description" };
        var updatedTopic = new Topic { Id = topicId, UserId = userId, Title = topicDto.title, Description = topicDto.description };

        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(topicId)).ReturnsAsync(existingTopic);
        _topicRepository.Setup(repo => repo.ExistsTopicByTitleAndIdAsync(topicDto.title, topicId)).ReturnsAsync(false);
        _topicRepository.Setup(repo => repo.UpdateTopicAsync(It.IsAny<Topic>())).ReturnsAsync(updatedTopic);
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        
        // Act
        var result = await _topicService.UpdateTopic(topicId.ToString(), topicDto);
        
        // Assert
        result.Id.Should().Be(topicId);
        result.UserId.Should().Be(userId);
        result.Title.Should().Be(updatedTopic.Title);
        result.Description.Should().Be(updatedTopic.Description);
        
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(topicDto.title, topicId), Times.Once);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Once);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.Is<Topic>(t => 
            t.UserId == userId &&
            t.Title == topicDto.title &&
            t.Description == topicDto.description)), Times.Once);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = "invalid-topic-id";
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title", description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Invalid topic id.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicTitleIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: null, description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicTitleIsEmpty()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "", description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicDescriptionIsNull()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title", description: null);
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicDescriptionIsEmpty()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title", description: "");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Topic title and description are required.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowUnauthorizedAccessException_WhenUserIdAndTopicUserIdAreDifferent()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title", description: "Topic 1 Description");
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = Guid.NewGuid(), UserId = Guid.NewGuid().ToString() });
        
        // Act
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("You can only update your own topics.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    [Fact]
    public async void UpdateTopic_ShouldThrowArgumentException_WhenTopicTitleExists()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var topicDto = new TopicUpdateDto(title: "Topic 1 Title", description: "Topic 1 Description");

        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = Guid.NewGuid(), UserId = userId, Title = topicDto.title, Description = topicDto.description});
        _topicRepository.Setup(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(true);

        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.UpdateTopic(topicId, topicDto)
        );

        exception.Message.Should().Be("Another topic with this title already exists.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAndIdAsync(It.IsAny<string>(), It.IsAny<Guid>()), Times.Once);
        _topicRepository.Verify(repo => repo.UpdateTopicAsync(It.IsAny<Topic>()), Times.Never);
    }
    
    
    [Fact]
    public async void DeleteTopic_ShouldThrowArgumentException_WhenTopicIdIsInvalid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = "invalid-topic-id";
        
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        
        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _topicService.DeleteTopic(topicId)
        );

        exception.Message.Should().Be("Invalid topic id.");
        
        // Assert
        _topicRepository.Verify(repo => repo.ExistsTopicByTitleAsync(It.IsAny<string>()), Times.Never);
        _topicRepository.Verify(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>()), Times.Never);
        _topicRepository.Verify(repo => repo.DeleteTopicAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void DeleteTopic_ShouldDeleteTopic_WhenInputIsValid()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid();
        
        // Arrange
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = topicId, UserId = userId });
        _topicRepository.Setup(repo => repo.DeleteTopicAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        
        // Act
        var result = await _topicService.DeleteTopic(topicId.ToString());
        
        // Assert
        result.Should().BeTrue();
        _topicRepository.Verify(repo => repo.DeleteTopicAsync(It.IsAny<Guid>()), Times.Once);
    }
    
    [Fact]
    public async void DeleteTopic_ShouldThrowArgumentException_WhenTopicIdNotFound()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Topic)null);
        
        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _topicService.DeleteTopic(topicId)
        );

        exception.Message.Should().Be("Topic not found.");
        
        // Assert
        _topicRepository.Verify(repo => repo.DeleteTopicAsync(It.IsAny<Guid>()), Times.Never);
    }
    
    [Fact]
    public async void DeleteTopic_ShouldThrowUnauthorizedAccessException_WhenUserIdAndTopicUserIdAreDifferent()
    {
        var userId = Guid.NewGuid().ToString();
        var topicId = Guid.NewGuid().ToString();
        
        // Arrange
        
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(new Claim[] { new Claim("id", userId) }));
        
        _httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(new DefaultHttpContext { User = claimsPrincipal });
        _topicRepository.Setup(repo => repo.GetTopicByIdAsync(It.IsAny<Guid>())).ReturnsAsync(new Topic { Id = Guid.NewGuid(), UserId = Guid.NewGuid().ToString() });
        
        // Act
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _topicService.DeleteTopic(topicId)
        );

        exception.Message.Should().Be("You can only delete your own topics.");
        
        // Assert
        _topicRepository.Verify(repo => repo.DeleteTopicAsync(It.IsAny<Guid>()), Times.Never);
    }
}