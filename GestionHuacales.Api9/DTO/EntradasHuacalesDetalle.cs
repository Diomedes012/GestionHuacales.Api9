using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionHuacales.Api9.DTO;

public class EntradasHuacalesDetalleDTO
{
    public int TipoId { get; set; }

    public int Cantidad { get; set; }

    public double Precio { get; set; }
}

