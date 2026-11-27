using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class EventTypeRepository : IEventTypeRepository
{
    private readonly ApplicationDbContext _context;

    public EventTypeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EventType>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.EventTypes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<EventType?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        return _context.EventTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(EventType eventType, CancellationToken cancellationToken)
    {
        await _context.EventTypes.AddAsync(eventType, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(EventType eventType, CancellationToken cancellationToken)
    {
        _context.EventTypes.Update(eventType);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(EventType eventType, CancellationToken cancellationToken)
    {
        _context.EventTypes.Remove(eventType);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
