using SistemaFacturacion.Domain;

namespace SistemaFacturacion.Application.Interfaces;

public interface IFacturaRepository
{
    Task<Factura?> GetByIdAsync(int id);
    Task<IEnumerable<Factura>> GetAllAsync();
    Task<IEnumerable<Factura>> GetAllWithClienteAsync();
    Task AddAsync(Factura factura);
    Task<int> CountAsync();

}