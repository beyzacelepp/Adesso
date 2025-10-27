using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Domain.Constants;
using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Domain.Enums;
using Microsoft.Extensions.Caching.Memory;

namespace AdessoWorldLeague.Infrastructure.Services;

public class DrawService : IDrawService
{
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<Draw> _drawRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemoryCache _cache;

    public DrawService(
        IRepository<Team> teamRepository,
        IRepository<Draw> drawRepository,
        IUnitOfWork unitOfWork,
        IMemoryCache cache)
    {
        _teamRepository = teamRepository;
        _drawRepository = drawRepository;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<Draw> CreateDrawAsync(
        string drawerFirstName, 
        string drawerLastName, 
        GroupSize groupSize, 
        CancellationToken cancellationToken = default)
    {
        var teams = await GetTeamsFromCacheAsync(cancellationToken);
        
        // Grup sayısına göre kaç takım olacağını hesapla
        int numberOfGroups = (int)groupSize;
        int teamsPerGroup = 32 / numberOfGroups;

        var createdBy = $"{drawerFirstName} {drawerLastName}";
        
        var draw = new Draw
        {
            DrawerFirstName = drawerFirstName,
            DrawerLastName = drawerLastName,
            GroupCount = groupSize,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy,
            Groups = new List<Group>()
        };

        // Grupları oluştur ve draw'a ekle
        for (int i = 0; i < numberOfGroups; i++)
        {
            var group = new Group
            {
                GroupName = DrawConstants.GroupNames[i],
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                Draw = draw,
                GroupTeams = new List<GroupTeam>()
            };
            draw.Groups.Add(group);
        }

        // Takımları ülkelerine göre grupla
        var teamsByCountry = teams.GroupBy(t => t.CountryId).ToList();
        
        // TeamId -> CountryId mapping (performans için)
        var teamCountryMap = teams.ToDictionary(t => t.Id, t => t.CountryId);
        
        var random = new Random();
        int drawOrder = 0;

        // Her ülkeden sırayla takım çek
        for (int round = 0; round < teamsPerGroup; round++)
        {
            // Her tur için ülkeleri karıştır 
            var shuffledCountries = teamsByCountry.OrderBy(x => random.Next()).ToList();
            
            for (int groupIndex = 0; groupIndex < numberOfGroups; groupIndex++)
            {
                var currentGroup = draw.Groups.ToList()[groupIndex];
                
                // Her grupta farklı ülkelerden takımlar olmalı
                var usedCountriesInGroup = currentGroup.GroupTeams
                    .Select(gt => teamCountryMap[gt.TeamId]) // TeamId'den CountryId'yi map'ten al
                    .ToHashSet();

                // Henüz kullanılmamış bir ülke bul
                Team? selectedTeam = null;
                foreach (var countryGroup in shuffledCountries)
                {
                    if (!usedCountriesInGroup.Contains(countryGroup.Key))
                    {
                        // Bu ülkeden henüz gruba atanmamış bir takım bul
                        var usedTeamIds = draw.Groups.SelectMany(g => g.GroupTeams).Select(gt => gt.TeamId).ToHashSet();
                        var availableTeam = countryGroup
                            .FirstOrDefault(t => !usedTeamIds.Contains(t.Id));

                        if (availableTeam != null)
                        {
                            selectedTeam = availableTeam;
                            break;
                        }
                    }
                }

                if (selectedTeam == null)
                {
                    throw new InvalidOperationException(
                        $"Grup {currentGroup.GroupName} için uygun takım bulunamadı. " +
                        $"Round: {round}, GroupIndex: {groupIndex}, " +
                        $"Kullanılan ülkeler: {string.Join(", ", usedCountriesInGroup)}");
                }

                var groupTeam = new GroupTeam
                {
                    DrawOrder = drawOrder++,
                    TeamId = selectedTeam.Id,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };
                
                currentGroup.GroupTeams.Add(groupTeam);
            }
        }
        
        await _drawRepository.AddAsync(draw, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return draw;
    }


    private async Task<List<Team>> GetTeamsFromCacheAsync(CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(DrawConstants.CacheKeys.Teams, out List<Team>? cachedTeams) && cachedTeams != null)
        {
            return cachedTeams;
        }

        var teams = await _teamRepository.GetAllAsync(cancellationToken);

        var cacheOptions = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(DrawConstants.CacheDurations.Teams),
            Priority = CacheItemPriority.High 
        };

        _cache.Set(DrawConstants.CacheKeys.Teams, teams, cacheOptions);

        return teams;
    }
}

