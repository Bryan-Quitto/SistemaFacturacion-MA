using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacion.Domain;

public class DetalleFactura
{
    public int Id { get; set; }

    public int FacturaId { get; set; }
    public Factura? Factura { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PrecioUnitario { get; set; }

    [NotMapped]
    public decimal SubtotalLinea => Cantidad * PrecioUnitario;
}