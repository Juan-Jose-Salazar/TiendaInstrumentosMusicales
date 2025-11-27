using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;
using lib_presentaciones.Implementaciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentacion.Pages.Ventanas
{
    public class ProductosModel : PageModel
    {
        private readonly IProductosPresentacion presentador;

        public ProductosModel(IProductosPresentacion presentador)
        {
            this.presentador = presentador;
            Filtro = new Productos();
        }

        // ---------------- PROPIEDADES BIND ----------------
        [BindProperty] public Enumerables.Ventanas Accion { get; set; }
        [BindProperty] public Productos? Actual { get; set; }
        [BindProperty] public Productos? Filtro { get; set; }
        [BindProperty] public List<Productos>? Lista { get; set; }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        // ---------------- BOTÓN: REFRESCAR ----------------
        public void OnPostBtRefrescar()
        {
            try
            {
                Filtro!.Nombre = Filtro!.Nombre ?? "";
                Filtro!.Marca = Filtro!.Marca ?? "";
                Filtro!.Modelo = Filtro!.Modelo ?? "";

                Accion = Enumerables.Ventanas.Listas;

                var task = presentador.Filtro(Filtro!);
                task.Wait();

                Lista = task.Result;
                Actual = null;
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: NUEVO ----------------
        public void OnPostBtNuevo()
        {
            try
            {
                Accion = Enumerables.Ventanas.Editar;
                Actual = new Productos();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: MODIFICAR ----------------
        public void OnPostBtModificar(string data)
        {
            try
            {
                OnPostBtRefrescar();
                Accion = Enumerables.Ventanas.Editar;

                Actual = Lista!.FirstOrDefault(x => x.Id.ToString() == data);
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: GUARDAR ----------------
        public void OnPostBtGuardar()
        {
            try
            {
                Accion = Enumerables.Ventanas.Editar;

                Task<Productos>? task = null;

                if (Actual!.Id == 0)
                    task = presentador.Guardar(Actual!);
                else
                    task = presentador.Modificar(Actual!);

                task!.Wait();
                Actual = task.Result;

                Accion = Enumerables.Ventanas.Listas;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: CONFIRMAR BORRADO (POPUP) ----------------
        public void OnPostBtBorrarVal(string data)
        {
            try
            {
                OnPostBtRefrescar();
                Accion = Enumerables.Ventanas.Borrar;

                Actual = Lista!.FirstOrDefault(x => x.Id.ToString() == data);
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: BORRAR ----------------
        public void OnPostBtBorrar()
        {
            try
            {
                var task = presentador.Borrar(Actual!);
                task.Wait();

                Actual = task.Result;

                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                LogConversor.Log(ex, ViewData!);
            }
        }

        // ---------------- BOTÓN: CANCELAR ----------------
        public void OnPostBtCancelar()
        {
            try
            {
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


