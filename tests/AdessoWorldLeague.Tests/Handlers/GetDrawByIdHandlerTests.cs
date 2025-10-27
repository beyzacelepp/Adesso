using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Application.Operations.Draw.Queries.GetById;
using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Domain.Exceptions;
using AutoMapper;
using FluentAssertions;
using Moq;

namespace AdessoWorldLeague.Tests.Handlers;

[TestClass]
public class GetDrawByIdHandlerTests
{
    private Mock<IRepository<Draw>> _drawRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private GetDrawByIdHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _drawRepositoryMock = new Mock<IRepository<Draw>>();
        _mapperMock = new Mock<IMapper>();
        
        _handler = new GetDrawByIdHandler(
            _drawRepositoryMock.Object,
            _mapperMock.Object);
    }

    [TestMethod]
    public async Task Handle_WithValidId_Should_ReturnDrawResponse()
    {
        // Arrange
        var drawId = 1;
        var request = new GetDrawByIdRequest { DrawId = drawId };
        
        var draw = new Draw
        {
            Id = drawId,
            DrawerFirstName = "Test",
            DrawerLastName = "User"
        };

        var expectedResponse = new GetDrawByIdResponse
        {
            Id = drawId,
            DrawerFirstName = "Test",
            DrawerLastName = "User"
        };

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(drawId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<GetDrawByIdResponse>(draw))
            .Returns(expectedResponse);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);
        
        _drawRepositoryMock.Verify(x => x.GetByIdAsync(
            drawId, 
            It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [TestMethod]
    public async Task Handle_WithNonExistentId_Should_ThrowDomainException()
    {
        // Arrange
        var drawId = 999;
        var request = new GetDrawByIdRequest { DrawId = drawId };

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(drawId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Draw?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage($"{drawId} not found.");
    }

    [TestMethod]
    public async Task Handle_Should_CallMapperWithCorrectDraw()
    {
        // Arrange
        var request = new GetDrawByIdRequest { DrawId = 5 };
        var draw = new Draw { Id = 5 };

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<GetDrawByIdResponse>(draw))
            .Returns(new GetDrawByIdResponse { Id = 5 });

        // Act
        await _handler.Handle(request, CancellationToken.None);

        // Assert
        _mapperMock.Verify(x => x.Map<GetDrawByIdResponse>(draw), Times.Once);
    }

    [TestMethod]
    public async Task Handle_Should_PassCancellationTokenToRepository()
    {
        // Arrange
        var request = new GetDrawByIdRequest { DrawId = 1 };
        var draw = new Draw { Id = 1 };
        var cancellationToken = new CancellationToken();

        _drawRepositoryMock
            .Setup(x => x.GetByIdAsync(1, cancellationToken))
            .ReturnsAsync(draw);

        _mapperMock
            .Setup(x => x.Map<GetDrawByIdResponse>(It.IsAny<Draw>()))
            .Returns(new GetDrawByIdResponse());

        // Act
        await _handler.Handle(request, cancellationToken);

        // Assert
        _drawRepositoryMock.Verify(x => x.GetByIdAsync(
            1, 
            cancellationToken), 
            Times.Once);
    }
}

