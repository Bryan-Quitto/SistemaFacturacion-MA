using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;

namespace SistemaFacturacion.Application.Services;

public class ProductoService
{
    private readonly IProductoRepository _productoRepository;

    public ProductoService(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    public Task<IEnumerable<Producto>> GetAllProductos()
    {
        return _productoRepository.GetAllAsync();
    }

    public Task AddProducto(Producto producto)
    {
        return _productoRepository.AddAsync(producto);
    }

    public Task UpdateProducto(Producto producto)
    {
        return _productoRepository.UpdateAsync(producto);
    }

    public Task DesactivarProducto(int id)
    {
        return _productoRepository.DeleteAsync(id);
    }
    public Task<int> GetTotalProductosActivos()
    {
        return _productoRepository.CountAsync();
    }
}