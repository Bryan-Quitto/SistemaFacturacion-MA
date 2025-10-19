using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;
using SistemaFacturacion.Infrastructure.Persistence;

namespace SistemaFacturacion.Infrastructure.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly ApplicationDbContext _context;

    public FacturaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Factura?> GetByIdAsync(int id)
    {
        return await _context.Facturas.Include(f => f.Detalles).FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<IEnumerable<Factura>> GetAllAsync()
    {
        return await _context.Facturas.AsNoTracking().ToListAsync();
    }
    
    public async Task<IEnumerable<Factura>> GetAllWithClienteAsync()
    {
        return await _context.Facturas
            .Include(f => f.Cliente)
            .AsNoTracking()
            .OrderByDescending(f => f.FechaEmision)
            .ToListAsync();
    }

    public async Task AddAsync(Factura factura)
    {
        await _context.Facturas.AddAsync(factura);
        await _context.SaveChangesAsync();
    }
    public async Task<int> CountAsync()
    {
        return await _context.Facturas.CountAsync();
    }
}