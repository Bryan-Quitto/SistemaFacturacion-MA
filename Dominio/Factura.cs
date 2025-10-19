using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacion.Domain;

public class Factura
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string NumeroFactura { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime FechaEmision { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Subtotal { get; set; }
    
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Impuestos { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Total { get; set; }

    public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
}