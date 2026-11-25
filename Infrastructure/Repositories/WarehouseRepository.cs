using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class WarehouseRepository : IWarehouseRepository
{
    private readonly ApplicationDbContext _context;
    public WarehouseRepository(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Warehouses.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        await _context.Warehouses.AddAsync(warehouse, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        _context.Warehouses.Update(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        _context.Warehouses.Remove(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
