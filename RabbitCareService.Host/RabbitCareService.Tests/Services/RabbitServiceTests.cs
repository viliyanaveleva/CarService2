using Microsoft.Extensions.Logging;
using Moq;
using RabbitCareService.BL.Services;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Requests;
using Xunit;

namespace RabbitCareService.Tests.Services;

public class RabbitServiceTests
{
    private readonly Mock<IRabbitRepository> _repoMock;
    private readonly Mock<ILogger<RabbitService>> _loggerMock;
    private readonly RabbitService _service;

    public RabbitServiceTests()
    {
        _repoMock = new Mock<IRabbitRepository>();
        _loggerMock = new Mock<ILogger<RabbitService>>();

        _service = new RabbitService(_repoMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void AddRabbit_WhenRequestIsValid_ReturnsSuccessTrue_AndCallsRepository()
    {
        // Arrange
        var request = new AddRabbitRequest
        {
            Name = "Bunny",
            Age = 2,
            Breed = "Angora"
        };

        // Act
        var result = _service.AddRabbit(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Rabbit);
        Assert.Equal("Bunny", result.Rabbit!.Name);

        _repoMock.Verify(r => r.Add(It.IsAny<Rabbit>()), Times.Once);
    }

    [Fact]
    public void AddRabbit_WhenRequestIsNull_ReturnsSuccessFalse_AndDoesNotCallRepository()
    {
        // Act
        var result = _service.AddRabbit(null!);

        // Assert
        Assert.False(result.Success);

        _repoMock.Verify(r => r.Add(It.IsAny<Rabbit>()), Times.Never);
    }
}
