using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class PlaceRepository : IPlaceRepository
{
    private readonly ApplicationDbContext _context;
    public PlaceRepository(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<Place>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Places.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<Place?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Places.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Place place, CancellationToken cancellationToken)
    {
        await _context.Places.AddAsync(place, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Place place, CancellationToken cancellationToken)
    {
        _context.Places.Update(place);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Place place, CancellationToken cancellationToken)
    {
        _context.Places.Remove(place);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
