using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;

namespace SistemaFacturacion.Application.Services;

public class FacturaService
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IProductoRepository _productoRepository;

    public FacturaService(IFacturaRepository facturaRepository, IProductoRepository productoRepository)
    {
        _facturaRepository = facturaRepository;
        _productoRepository = productoRepository;
    }

    public Task<IEnumerable<Factura>> GetAllFacturasAsync()
    {
        return _facturaRepository.GetAllWithClienteAsync();
    }

    public async Task CrearFacturaAsync(Factura factura)
    {
        foreach (var detalle in factura.Detalles)
        {
            detalle.Producto = null;
        }

        factura.NumeroFactura = $"FACT-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
        factura.FechaEmision = DateTime.UtcNow;

        factura.Subtotal = factura.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
        factura.Impuestos = factura.Subtotal * 0.12m;
        factura.Total = factura.Subtotal + factura.Impuestos;

        await _facturaRepository.AddAsync(factura);

        foreach (var detalle in factura.Detalles)
        {
            var producto = await _productoRepository.GetByIdAsync(detalle.ProductoId);
            if (producto != null)
            {
                producto.Stock -= detalle.Cantidad;
                await _productoRepository.UpdateAsync(producto);
            }
        }
    }
    public Task<int> GetTotalFacturas()
    {
        return _facturaRepository.CountAsync();
    }
}