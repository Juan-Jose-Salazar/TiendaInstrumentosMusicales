using lib_dominio.Entidades;
using lib_presentaciones.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentacion.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IUsuariosPresentacion iPresentacion;

        public LoginModel(IUsuariosPresentacion presentacion)
        {
            iPresentacion = presentacion;
        }

        [BindProperty] public string Correo { get; set; } = "";
        [BindProperty] public string Contrasena { get; set; } = "";
        public string Mensaje { get; set; } = "";

        public void OnGet() { }

        public IActionResult OnPost()
        {
            try
            {
                var usuario = new Usuarios
                {
                    Correo = Correo,
                    Contrasena = Contrasena
                };

                var task = iPresentacion.Login(Correo, Contrasena);
                task.Wait();
                var result = task.Result;


                if (result == null)
                {
                    Mensaje = "Correo o contraseña incorrectos.";
                    return Page();
                }

                // Guardar sesión
                HttpContext.Session.SetInt32("IdUsuario", result.Id);
                HttpContext.Session.SetString("NombreUsuario", result.Nombre);
                HttpContext.Session.SetInt32("Rol", result.Rol);

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Mensaje = "Error inesperado: " + ex.Message;
                return Page();
            }
        }
    }
}

