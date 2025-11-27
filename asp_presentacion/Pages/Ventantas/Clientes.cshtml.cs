using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentacion.Pages.Ventanas
{
    public class ClientesModel : PageModel
    {
        private readonly IClientesPresentacion presentacion;

        public ClientesModel(IClientesPresentacion presentacion)
        {
            this.presentacion = presentacion;
        }

        // --------------------------- PROPIEDADES -----------------------------
        [BindProperty]
        public Enumerables.Ventanas Accion { get; set; } = Enumerables.Ventanas.Listas;

        [BindProperty]
        public Clientes? Actual { get; set; }

        [BindProperty]
        public Clientes Filtro { get; set; } = new Clientes();

        public List<Clientes>? Lista { get; set; }


        // --------------------------- MÉTODOS -----------------------------
        private async Task CargarLista()
        {
            var datos = await presentacion.Listar();

            if (!string.IsNullOrEmpty(Filtro.Nombre))
                datos = datos.Where(x => x.Nombre!.Contains(Filtro.Nombre, StringComparison.OrdinalIgnoreCase)).ToList();

            Lista = datos;
        }


        // --------------------------- GET -----------------------------
        public async Task OnGet()
        {
            await CargarLista();
            Accion = Enumerables.Ventanas.Listas;
        }


        // --------------------------- BOTÓN REFRESCAR -----------------------------
        public async Task<IActionResult> OnPostBtRefrescar()
        {
            await CargarLista();
            Accion = Enumerables.Ventanas.Listas;
            return Page();
        }


        // --------------------------- BOTÓN NUEVO -----------------------------
        public IActionResult OnPostBtNuevo()
        {
            Accion = Enumerables.Ventanas.Editar;
            Actual = new Clientes();
            return Page();
        }


        // --------------------------- BOTÓN GUARDAR -----------------------------
        public async Task<IActionResult> OnPostBtGuardar()
        {
            try
            {
                if (Actual == null)
                    throw new Exception("lbFaltaInformacion");

                // Validaciones simples
                if (Actual.Documento <= 0)
                    throw new Exception("Documento inválido");

                if (string.IsNullOrWhiteSpace(Actual.Nombre))
                    throw new Exception("El nombre es obligatorio");

                if (Actual.Id == 0)
                    Actual = await presentacion.Guardar(Actual);
                else
                    Actual = await presentacion.Modificar(Actual);

                ViewData["Mensaje"] = "Datos guardados correctamente";

                await CargarLista();
                Accion = Enumerables.Ventanas.Listas;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }

            return Page();
        }


        // --------------------------- BOTÓN MODIFICAR -----------------------------
        public async Task<IActionResult> OnPostBtModificar(long data)
        {
            await CargarLista();

            Actual = Lista!.FirstOrDefault(x => x.Id == data);
            if (Actual == null)
            {
                ViewData["Mensaje"] = "Cliente no encontrado";
                return Page();
            }

            Accion = Enumerables.Ventanas.Editar;
            return Page();
        }


        // --------------------------- BOTÓN BORRAR (PREVIEW) -----------------------------
        public async Task<IActionResult> OnPostBtBorrarVal(long data)
        {
            await CargarLista();

            Actual = Lista!.FirstOrDefault(x => x.Id == data);
            if (Actual == null)
            {
                ViewData["Mensaje"] = "Cliente no encontrado";
                return Page();
            }

            Accion = Enumerables.Ventanas.Borrar;
            return Page();
        }


        // --------------------------- BOTÓN BORRAR (CONFIRMADO) -----------------------------
        public async Task<IActionResult> OnPostBtBorrar()
        {
            try
            {
                if (Actual == null)
                    throw new Exception("lbFaltaInformacion");

                await presentacion.Borrar(Actual);
                ViewData["Mensaje"] = "Cliente eliminado correctamente";

                await CargarLista();
                Accion = Enumerables.Ventanas.Listas;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }

            return Page();
        }


        // --------------------------- BOTÓN CANCELAR -----------------------------
        public async Task<IActionResult> OnPostBtCancelar()
        {
            await CargarLista();
            Accion = Enumerables.Ventanas.Listas;
            return Page();
        }
    }
}
