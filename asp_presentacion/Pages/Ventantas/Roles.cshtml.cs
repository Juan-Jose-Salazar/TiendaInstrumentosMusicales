using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentacion.Pages.Ventanas
{
    public class RolesModel : PageModel
    {
        private IRolesPresentacion? iPresentacion = null;

        public RolesModel(IRolesPresentacion iPresentacion)
        {
            try
            {
                this.iPresentacion = iPresentacion;
                Filtro = new Roles();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        [BindProperty] public Enumerables.Ventanas Accion { get; set; }
        [BindProperty] public Roles? Filtro { get; set; }
        [BindProperty] public List<Roles>? Lista { get; set; }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                Filtro!.Nombre = Filtro.Nombre ?? "";
                Accion = Enumerables.Ventanas.Listas;

                var task = this.iPresentacion!.Listar();
                task.Wait();

                // Aplicar filtro por nombre manualmente
                var listaOriginal = task.Result;

                Lista = listaOriginal
                    .Where(x => x.Nombre.ToLower().Contains(Filtro.Nombre.ToLower()))
                    .ToList();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }
    }
}

