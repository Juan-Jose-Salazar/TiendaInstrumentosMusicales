using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using lib_dominio.Entidades;
using lib_presentaciones.Interfaces;

namespace Presentacion.Pages
{
    public class FacturasModel : PageModel
    {
        private readonly IFacturasPresentacion _facturas;
        private readonly IClientesPresentacion _clientes;
        private readonly IProductosPresentacion _productos;

        public FacturasModel(
            IFacturasPresentacion facturas,
            IClientesPresentacion clientes,
            IProductosPresentacion productos)
        {
            _facturas = facturas;
            _clientes = clientes;
            _productos = productos;
        }

        // Para la vista
        [BindProperty]
        public Facturas Factura { get; set; } = new Facturas();

        [BindProperty]
        public List<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();

        public List<Clientes> ListaClientes { get; set; } = new List<Clientes>();
        public List<Productos> ListaProductos { get; set; } = new List<Productos>();

        public async Task<IActionResult> OnGet()
        {
            ListaClientes = await _clientes.Listar();
            ListaProductos = await _productos.Listar();

            Factura = new Facturas
            {
                Fecha = DateTime.Now
            };

            return Page();
        }

        //-------------------------------------------------------
        // AGREGAR DETALLE DESDE FORM
        //-------------------------------------------------------
        public async Task<IActionResult> OnPostAgregarDetalle()
        {
            ListaClientes = await _clientes.Listar();
            ListaProductos = await _productos.Listar();

            if (!int.TryParse(Request.Form["producto"], out int idProducto)) return Page();
            if (!int.TryParse(Request.Form["cantidad"], out int cantidad)) return Page();

            var prod = ListaProductos.FirstOrDefault(p => p.Id == idProducto);
            if (prod == null) return Page();

            // Crear detalle
            Detalles.Add(new DetalleFactura
            {
                IdProducto = prod.Id,
                Cantidad = cantidad,
                PrecioUnitario = prod.Precio,
                Subtotal = prod.Precio * cantidad,
                _Instrumento = prod
            });

            // Recalcular total
            Factura.Total = Detalles.Sum(d => d.Subtotal);

            return Page();
        }

        //-------------------------------------------------------
        // BORRAR DETALLE
        //-------------------------------------------------------
        public async Task<IActionResult> OnPostBorrarDetalle(int index)
        {
            ListaClientes = await _clientes.Listar();
            ListaProductos = await _productos.Listar();

            if (index >= 0 && index < Detalles.Count)
                Detalles.RemoveAt(index);

            Factura.Total = Detalles.Sum(d => d.Subtotal);

            return Page();
        }

        //-------------------------------------------------------
        // GUARDAR FACTURA COMPLETA
        //-------------------------------------------------------
        public async Task<IActionResult> OnPostGuardar()
        {
            ListaClientes = await _clientes.Listar();
            ListaProductos = await _productos.Listar();

            if (Detalles.Count == 0)
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto.");
                return Page();
            }

            // Guardar factura con detalles vía DTO
            var facturaGuardada = await _facturas.GuardarFacturaConDetalles(Factura, Detalles);

            if (facturaGuardada == null)
            {
                ModelState.AddModelError("", "No se pudo guardar la factura.");
                return Page();
            }

            TempData["ok"] = "Factura registrada correctamente.";
            return RedirectToPage("/Facturas/Facturas");
        }
    }
}
