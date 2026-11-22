using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class StageRepository : IStageRepository
{
    private readonly ApplicationDbContext _context;

    public StageRepository(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<Stage>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Stages.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<Stage?> GetByIdAsync(long id, CancellationToken cancellationToken) =>
        _context.Stages.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Stage stage, CancellationToken cancellationToken)
    {
        await _context.Stages.AddAsync(stage, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Stage stage, CancellationToken cancellationToken)
    {
        _context.Stages.Update(stage);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Stage stage, CancellationToken cancellationToken)
    {
        _context.Stages.Remove(stage);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
