using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentacion.Pages.Ventanas
{
    public class UsuariosModel : PageModel
    {
        private IUsuariosPresentacion? iPresentacion = null;

        public UsuariosModel(IUsuariosPresentacion iPresentacion)
        {
            try
            {
                this.iPresentacion = iPresentacion;
                Filtro = new Usuarios();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // --------------------- PROPIEDADES ---------------------
        [BindProperty] public Enumerables.Ventanas Accion { get; set; }
        [BindProperty] public Usuarios? Actual { get; set; }
        [BindProperty] public Usuarios? Filtro { get; set; }
        [BindProperty] public List<Usuarios>? Lista { get; set; }
        [BindProperty] public List<Roles>? RolesLista { get; set; }


        // ============================================================
        // 🔹 Método para cargar la lista de roles (se usa en varios lados)
        // ============================================================
        private void CargarRoles()
        {
            var taskRoles = this.iPresentacion!.ListarRoles();
            taskRoles.Wait();
            RolesLista = taskRoles.Result;
        }


        // --------------------- GET ---------------------
        public void OnGet()
        {
            CargarRoles();
            OnPostBtRefrescar();
        }


        // --------------------- REFRESCAR LISTA ---------------------
        public void OnPostBtRefrescar()
        {
            try
            {
                CargarRoles();

                Filtro!.Correo = Filtro.Correo ?? "";
                Filtro!.Nombre = Filtro.Nombre ?? "";

                Accion = Enumerables.Ventanas.Listas;

                var task = this.iPresentacion!.Listar();
                task.Wait();

                Lista = task.Result
                    .Where(x =>
                        x.Nombre.ToLower().Contains(Filtro.Nombre.ToLower()) ||
                        x.Correo.ToLower().Contains(Filtro.Correo.ToLower())
                    )
                    .ToList();

                Actual = null;
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- NUEVO ---------------------
        public void OnPostBtNuevo()
        {
            try
            {
                CargarRoles();

                Accion = Enumerables.Ventanas.Editar;
                Actual = new Usuarios();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- EDITAR ---------------------
        public void OnPostBtModificar(string data)
        {
            try
            {
                CargarRoles();

                OnPostBtRefrescar();
                Accion = Enumerables.Ventanas.Editar;

                Actual = Lista!.FirstOrDefault(x => x.Id.ToString() == data);
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- GUARDAR ---------------------
        public void OnPostBtGuardar()
        {
            try
            {
                CargarRoles();

                Accion = Enumerables.Ventanas.Editar;

                Task<Usuarios?> task;

                if (Actual!.Id == 0)
                    task = this.iPresentacion!.Guardar(Actual);
                else
                    task = this.iPresentacion!.Modificar(Actual);

                task.Wait();
                Actual = task.Result;

                Accion = Enumerables.Ventanas.Listas;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- CONFIRMAR BORRADO ---------------------
        public void OnPostBtBorrarVal(string data)
        {
            try
            {
                CargarRoles();

                OnPostBtRefrescar();
                Accion = Enumerables.Ventanas.Borrar;

                Actual = Lista!.FirstOrDefault(x => x.Id.ToString() == data);
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- BORRAR ---------------------
        public void OnPostBtBorrar()
        {
            try
            {
                var task = this.iPresentacion!.Borrar(Actual!);
                task.Wait();

                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }


        // --------------------- CANCELAR ---------------------
        public void OnPostBtCancelar()
        {
            try
            {
                CargarRoles();

                Accion = Enumerables.Ventanas.Listas;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }
    }
}
