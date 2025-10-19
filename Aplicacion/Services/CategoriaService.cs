using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;

namespace SistemaFacturacion.Application.Services;

public class CategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Task<IEnumerable<Categoria>> GetAllCategorias()
    {
        return _categoriaRepository.GetAllAsync();
    }
    
    public Task AddCategoria(Categoria categoria)
    {
        return _categoriaRepository.AddAsync(categoria);
    }

    public Task UpdateCategoria(Categoria categoria)
    {
        return _categoriaRepository.UpdateAsync(categoria);
    }

    public Task DeleteCategoria(int id)
    {
        return _categoriaRepository.DeleteAsync(id);
    }
}