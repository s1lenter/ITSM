using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class MoveTypeRepository : IMoveTypeRepository
{
    private readonly ApplicationDbContext _context;

    public MoveTypeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<MoveType>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.MoveTypes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<MoveType?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.MoveTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(MoveType moveType, CancellationToken cancellationToken)
    {
        await _context.MoveTypes.AddAsync(moveType, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(MoveType moveType, CancellationToken cancellationToken)
    {
        _context.MoveTypes.Update(moveType);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(MoveType moveType, CancellationToken cancellationToken)
    {
        _context.MoveTypes.Remove(moveType);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
