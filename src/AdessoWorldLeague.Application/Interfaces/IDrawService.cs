using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Domain.Enums;

namespace AdessoWorldLeague.Application.Interfaces;

public interface IDrawService
{
    Task<Draw> CreateDrawAsync(string drawerFirstName, string drawerLastName, GroupSize groupSize, CancellationToken cancellationToken = default);
}

