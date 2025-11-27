using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace asp_presentacion.Filtros
{
    public class AutorizacionFiltro : IPageFilter
    {
        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            var page = context.ActionDescriptor.DisplayName!.ToLower();

            // Permitir login
            if (page.Contains("login"))
                return;

            // Leer sesión
            var http = context.HttpContext;
            var idUsuario = http.Session.GetInt32("IdUsuario");

            // Si no hay sesión -> mandar a Login
            if (idUsuario == null || idUsuario == 0)
            {
                context.Result = new RedirectToPageResult("/Ventantas/Login");
            }
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
        {
        }

        public void OnPageHandlerSelected(PageHandlerSelectedContext context)
        {
        }
    }
}

