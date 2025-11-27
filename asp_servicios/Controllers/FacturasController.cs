using asp_servicios.Nucleo;
using lib_dominio.Entidades;
using lib_repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]/[action]")]
public class FacturasController : ControllerBase
{
    private readonly IFacturasAplicacion _facturasApp;
    private readonly IConexion _conexion;

    public FacturasController(IFacturasAplicacion facturasApp, IConexion conexion)
    {
        _facturasApp = facturasApp;
        _conexion = conexion;
        string? str = Configuracion.ObtenerValor("StringConexion");
        _facturasApp.Configurar(str);
        _conexion.StringConexion = str;
    }

    [HttpPost]
    public List<Facturas> Listar()
    {
        return _facturasApp.Listar();
    }

    [HttpPost]
    [Route("Guardar")]
    public IActionResult Guardar([FromBody] FacturaDTO dto)
    {
        try
        {
            if (dto == null)
                return BadRequest(new { Error = "DTO nulo" });

            if (dto.Factura == null)
                return BadRequest(new { Error = "La factura no fue enviada" });

            if (dto.Detalles == null || dto.Detalles.Count == 0)
                return BadRequest(new { Error = "Debe enviar al menos un detalle" });

            // 1. Calcular total
            decimal total = 0;

            foreach (var det in dto.Detalles)
            {
                det.Subtotal = det.Cantidad * det.PrecioUnitario;
                total += det.Subtotal;
            }

            dto.Factura.Total = total;

            // 2. Guardar factura
            var factura = _facturasApp.Guardar(dto.Factura);

            if (factura == null)
                return BadRequest(new { Error = "No se pudo guardar la factura" });

            // 3. Guardar detalles
            foreach (var det in dto.Detalles)
            {
                det.IdFactura = factura.Id;
                _conexion.DetalleFactura!.Add(det);
            }

            _conexion.SaveChanges();

            return Ok(new { Entidad = factura });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }


    [HttpPost]
    public Facturas? Modificar([FromBody] Facturas entidad)
    {
        return _facturasApp.Modificar(entidad);
    }

    [HttpPost]
    public Facturas? Borrar([FromBody] Facturas entidad)
    {
        // Primero borrar los detalles de esa factura
        var detalles = _conexion.DetalleFactura!
            .Where(d => d.IdFactura == entidad.Id)
            .ToList();

        _conexion.DetalleFactura.RemoveRange(detalles);
        _conexion.SaveChanges();

        // Luego borrar factura
        return _facturasApp.Borrar(entidad);
    }

    public class FacturaDTO
    {
        public Facturas Factura { get; set; }
        public List<DetalleFactura> Detalles { get; set; }
    }

}

