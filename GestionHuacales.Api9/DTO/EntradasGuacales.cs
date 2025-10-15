using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionHuacales.Api9.DTO;
public class EntradasHuacalesDTO
{
    public string NombreCliente { get; set; }

    public EntradasHuacalesDetalleDTO[] Huacales {  get; set; }

}

