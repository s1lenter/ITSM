using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class AssetClassRepository : IAssetClassRepository
{
    private readonly ApplicationDbContext _context;

    public AssetClassRepository(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<AssetClass>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.AssetClasses.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<AssetClass?> GetByIdAsync(long id, CancellationToken cancellationToken) =>
        _context.AssetClasses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(AssetClass assetClass, CancellationToken cancellationToken)
    {
        await _context.AssetClasses.AddAsync(assetClass, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(AssetClass assetClass, CancellationToken cancellationToken)
    {
        _context.AssetClasses.Update(assetClass);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(AssetClass assetClass, CancellationToken cancellationToken)
    {
        _context.AssetClasses.Remove(assetClass);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
