using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Domain.Enums;
using AdessoWorldLeague.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Microsoft.Extensions.Caching.Memory;

namespace AdessoWorldLeague.Tests.Services;

[TestClass]
public class DrawServiceTests
{
    private Mock<IRepository<Team>> _teamRepositoryMock = null!;
    private Mock<IRepository<Draw>> _drawRepositoryMock = null!;
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;
    private IMemoryCache _cache = null!;
    private DrawService _drawService = null!;

    [TestInitialize]
    public void Setup()
    {
        _teamRepositoryMock = new Mock<IRepository<Team>>();
        _drawRepositoryMock = new Mock<IRepository<Draw>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        
        _drawService = new DrawService(
            _teamRepositoryMock.Object,
            _drawRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _cache);
    }

    [TestMethod]
    public async Task CreateDrawAsync_WithGroupSize4_ShouldCreate4GroupsWith8Teams()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Groups.Should().HaveCount(4);
        result.Groups.Should().OnlyContain(g => g.GroupTeams.Count == 8);
        result.DrawerFirstName.Should().Be("Test");
        result.DrawerLastName.Should().Be("User");
        result.GroupCount.Should().Be(GroupSize.Four);
    }

    [TestMethod]
    public async Task CreateDrawAsync_WithGroupSize8_ShouldCreate8GroupsWith4Teams()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Eight, 
            CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Groups.Should().HaveCount(8);
        result.Groups.Should().OnlyContain(g => g.GroupTeams.Count == 4);
    }

    [TestMethod]
    public async Task CreateDrawAsync_ShouldEnsureEachGroupHasTeamsFromDifferentCountries()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        var teamCountryMap = teams.ToDictionary(t => t.Id, t => t.CountryId);
        foreach (var group in result.Groups)
        {
            var countryIds = group.GroupTeams.Select(gt => teamCountryMap[gt.TeamId]).ToList();
            countryIds.Should().OnlyHaveUniqueItems("Each group should have teams from different countries");
        }
    }

    [TestMethod]
    public async Task CreateDrawAsync_ShouldEnsureEachTeamAppearsOnlyOnce()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        var allTeamIds = result.Groups
            .SelectMany(g => g.GroupTeams)
            .Select(gt => gt.TeamId)
            .ToList();

        allTeamIds.Should().HaveCount(32, "All 32 teams should be assigned");
        allTeamIds.Should().OnlyHaveUniqueItems("Each team should appear only once");
    }

    [TestMethod]
    public async Task CreateDrawAsync_ShouldUseRoundRobinDistribution()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        var drawOrders = result.Groups
            .SelectMany(g => g.GroupTeams.Select(gt => new { gt.DrawOrder, GroupName = g.GroupName }))
            .OrderBy(x => x.DrawOrder)
            .ToList();

        // İlk 4 takım A, B, C, D'ye dağıtılmalı (Round 0)
        drawOrders.Take(4).Select(x => x.GroupName).Should().BeEquivalentTo(new[] { "A", "B", "C", "D" });
        
        // Sonraki 4 takım tekrar A, B, C, D'ye dağıtılmalı (Round 1)
        drawOrders.Skip(4).Take(4).Select(x => x.GroupName).Should().BeEquivalentTo(new[] { "A", "B", "C", "D" });
    }

    [TestMethod]
    public async Task CreateDrawAsync_ShouldSetCreatedByAndCreatedAtFields()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        var result = await _drawService.CreateDrawAsync(
            "Ahmet", 
            "Yılmaz", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        result.CreatedBy.Should().Be("Ahmet Yılmaz");
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        result.Groups.Should().OnlyContain(g => g.CreatedBy == "Ahmet Yılmaz");
        result.Groups.Should().OnlyContain(g => g.CreatedAt <= DateTime.UtcNow);
    }

    [TestMethod]
    public async Task CreateDrawAsync_ShouldCallRepositoryAndUnitOfWorkCorrectly()
    {
        // Arrange
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        // Act
        await _drawService.CreateDrawAsync(
            "Test", 
            "User", 
            GroupSize.Four, 
            CancellationToken.None);

        // Assert
        _drawRepositoryMock.Verify(x => x.AddAsync(
            It.IsAny<Draw>(), 
            It.IsAny<CancellationToken>()), 
            Times.Once);
        
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(
            It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    #region Helper Methods

    private List<Team> GetTestTeams()
    {
        var countries = new List<Country>
        {
            new() { Id = 1, Name = "Türkiye", Code = "TR" },
            new() { Id = 2, Name = "Almanya", Code = "DE" },
            new() { Id = 3, Name = "Fransa", Code = "FR" },
            new() { Id = 4, Name = "Hollanda", Code = "NL" },
            new() { Id = 5, Name = "Portekiz", Code = "PT" },
            new() { Id = 6, Name = "İtalya", Code = "IT" },
            new() { Id = 7, Name = "İspanya", Code = "ES" },
            new() { Id = 8, Name = "Belçika", Code = "BE" }
        };

        var teams = new List<Team>();
        int teamId = 1;
        
        foreach (var country in countries)
        {
            for (int i = 1; i <= 4; i++)
            {
                teams.Add(new Team
                {
                    Id = teamId++,
                    Name = $"Team {country.Code} {i}",
                    CountryId = country.Id,
                    Country = country
                });
            }
        }

        return teams;
    }

    #endregion

    #region Cache Tests

    [TestMethod]
    public async Task CreateDrawAsync_ShouldUseCache_OnSecondCall()
    {
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        await _drawService.CreateDrawAsync("Test", "User", GroupSize.Four, CancellationToken.None);
        
        await _drawService.CreateDrawAsync("Test", "User", GroupSize.Four, CancellationToken.None);

        _teamRepositoryMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task CreateDrawAsync_WithMultipleDraws_ShouldUseCacheForSubsequentCalls()
    {
        var teams = GetTestTeams();
        _teamRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        for (int i = 0; i < 5; i++)
        {
            await _drawService.CreateDrawAsync($"User{i}", "Test", GroupSize.Four, CancellationToken.None);
        }

        _teamRepositoryMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion
}

