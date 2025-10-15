using GestionHuacales.Api9.DTO;
using GestionHuacales.Api9.Models;
using GestionHuacales.Api9.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestionHuacales.Api9.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntradasHuacalesController (EntradasGuacalesService entradasGuacalesService): ControllerBase
{
    // GET: api/<EntradasHuacalesController>
    [HttpGet]
    public async Task<EntradasHuacalesDTO[]> Get()
    {
        return await entradasGuacalesService.Listar(h => true);
    }

    // GET api/<EntradasHuacalesController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
        return "value";
    }

    // POST api/<EntradasHuacalesController>
    [HttpPost]
    public async Task Post([FromBody] EntradasHuacalesDTO entradaHuacal)
    {
        var entrada = new EntradasHuacales
        {
            Fecha = DateTime.Now,
            NombreCliente = entradaHuacal.NombreCliente,
            EntradaHuacalDetalle = entradaHuacal.Huacales.Select(h => new EntradasHuacalesDetalle
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            } ).ToArray()
        };
        await entradasGuacalesService.Guardar(entrada);
    }

    // PUT api/<EntradasHuacalesController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<EntradasHuacalesController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
