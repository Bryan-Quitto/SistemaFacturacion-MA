using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;
using SistemaFacturacion.Infrastructure.Persistence;

namespace SistemaFacturacion.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly ApplicationDbContext _context;

    public CategoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> GetAllAsync()
    {
        return await _context.Set<Categoria>()
            .Where(c => c.Activo)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Categoria categoria)
    {
        await _context.Set<Categoria>().AddAsync(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Categoria categoria)
    {
        var categoriaExistente = await _context.Set<Categoria>().FindAsync(categoria.Id);
        if (categoriaExistente != null)
        {
            categoriaExistente.Nombre = categoria.Nombre;
            _context.Set<Categoria>().Update(categoriaExistente);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var categoria = await _context.Set<Categoria>().FindAsync(id);
        if (categoria != null)
        {
            categoria.Activo = false;
            await _context.SaveChangesAsync();
        }
    }
}