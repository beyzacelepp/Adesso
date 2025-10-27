using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;
using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Domain.Enums;
using AutoMapper;
using FluentAssertions;
using Moq;

namespace AdessoWorldLeague.Tests.Handlers;

[TestClass]
public class CreateDrawHandlerTests
{
    private Mock<IDrawService> _drawServiceMock = null!;
    private Mock<IRepository<Draw>> _drawRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private CreateDrawHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _drawServiceMock = new Mock<IDrawService>();
        _drawRepositoryMock = new Mock<IRepository<Draw>>();
        _mapperMock = new Mock<IMapper>();
        
        _handler = new CreateDrawHandler(
            _drawServiceMock.Object,
            _drawRepositoryMock.Object,
            _mapperMock.Object);
    }

    [TestMethod]
    public async Task Handle_Should_CallDrawServiceWithCorrectParameters()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Yılmaz",
            GroupCount = 4
        };

        var draw = new Draw
        {
            Id = 1,
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Yılmaz",
            GroupCount = GroupSize.Four,
            CreatedAt = DateTime.UtcNow,
            Groups = new List<Group>()
        };

        _drawServiceMock
            .Setup(x => x.CreateDrawAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<GroupSize>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<CreateDrawResponse>(It.IsAny<Draw>()))
            .Returns(new CreateDrawResponse { Id = 1 });

        // Act
        await _handler.Handle(request, CancellationToken.None);

        // Assert
        _drawServiceMock.Verify(x => x.CreateDrawAsync(
            "Ahmet",
            "Yılmaz",
            GroupSize.Four,
            It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [TestMethod]
    public async Task Handle_Should_ReturnMappedResponse()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Test",
            DrawerLastName = "User",
            GroupCount = 8
        };

        var draw = new Draw { Id = 5 };
        var expectedResponse = new CreateDrawResponse
        {
            Id = 5,
            DrawerFirstName = "Test",
            DrawerLastName = "User",
            GroupCount = 8
        };

        _drawServiceMock
            .Setup(x => x.CreateDrawAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<GroupSize>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<CreateDrawResponse>(draw))
            .Returns(expectedResponse);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);
    }

    [TestMethod]
    public async Task Handle_Should_MapDrawToResponse()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Test",
            DrawerLastName = "User",
            GroupCount = 4
        };

        var draw = new Draw { Id = 1 };
        var expectedResponse = new CreateDrawResponse
        {
            Id = 1,
            DrawerFirstName = "Test",
            DrawerLastName = "User",
            GroupCount = 4
        };

        _drawServiceMock
            .Setup(x => x.CreateDrawAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<GroupSize>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<CreateDrawResponse>(draw))
            .Returns(expectedResponse);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);
        _mapperMock.Verify(x => x.Map<CreateDrawResponse>(draw), Times.Once);
    }

    [TestMethod]
    public async Task Handle_WithGroupCount8_Should_ConvertToGroupSizeEight()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Test",
            DrawerLastName = "User",
            GroupCount = 8
        };

        var draw = new Draw { Id = 1 };

        _drawServiceMock
            .Setup(x => x.CreateDrawAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                GroupSize.Eight,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<CreateDrawResponse>(It.IsAny<Draw>()))
            .Returns(new CreateDrawResponse());

        // Act
        await _handler.Handle(request, CancellationToken.None);

        // Assert
        _drawServiceMock.Verify(x => x.CreateDrawAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            GroupSize.Eight,
            It.IsAny<CancellationToken>()), 
            Times.Once);
    }
}

