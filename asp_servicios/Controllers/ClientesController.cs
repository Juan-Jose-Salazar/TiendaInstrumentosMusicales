using asp_servicios.Nucleo;
using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_repositorios.Implementaciones;
using lib_repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ClientesController : ControllerBase
    {
        private IClientesAplicacion? iAplicacion = null;
        private TokenAplicacion? iAplicacionToken = null;

        public ClientesController(IClientesAplicacion iAplicacion, TokenAplicacion iAplicacionToken)
        {
            this.iAplicacion = iAplicacion;
            this.iAplicacionToken = iAplicacionToken;
        }

        private Dictionary<string, object> ObtenerDatos()
        {
            var datos = new StreamReader(Request.Body).ReadToEnd().ToString();
            if (string.IsNullOrEmpty(datos))
                datos = "{}";
            return JsonConversor.ConvertirAObjeto(datos);
        }

        // -------------------------------------------------------
        // LISTAR
        // -------------------------------------------------------
        [HttpPost]
        public string Listar()
        {
            var respuesta = new Dictionary<string, object>();

            try
            {
                var datos = ObtenerDatos();

                if (!iAplicacionToken!.Validar(datos))
                {
                    respuesta["Error"] = "lbNoAutenticacion";
                    return JsonConversor.ConvertirAString(respuesta);
                }

                iAplicacion!.Configurar(Configuracion.ObtenerValor("StringConexion"));

                respuesta["Entidades"] = iAplicacion.Listar();
                respuesta["Respuesta"] = "OK";
                respuesta["Fecha"] = DateTime.Now.ToString();
            }
            catch (Exception ex)
            {
                respuesta["Error"] = ex.Message;
                respuesta["Respuesta"] = "Error";
            }

            return JsonConversor.ConvertirAString(respuesta);
        }

        // -------------------------------------------------------
        // GUARDAR
        // -------------------------------------------------------
        [HttpPost]
        public string Guardar()
        {
            var respuesta = new Dictionary<string, object>();

            try
            {
                var datos = ObtenerDatos();

                if (!iAplicacionToken!.Validar(datos))
                {
                    respuesta["Error"] = "lbNoAutenticacion";
                    return JsonConversor.ConvertirAString(respuesta);
                }

                var entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                    JsonConversor.ConvertirAString(datos["Entidad"])
                );

                iAplicacion!.Configurar(Configuracion.ObtenerValor("StringConexion"));

                entidad = iAplicacion.Guardar(entidad);

                respuesta["Entidad"] = entidad!;
                respuesta["Respuesta"] = "OK";
                respuesta["Fecha"] = DateTime.Now.ToString();
            }
            catch (Exception ex)
            {
                respuesta["Error"] = ex.Message;
                respuesta["Respuesta"] = "Error";
            }

            return JsonConversor.ConvertirAString(respuesta);
        }

        // -------------------------------------------------------
        // MODIFICAR
        // -------------------------------------------------------
        [HttpPost]
        public string Modificar()
        {
            var respuesta = new Dictionary<string, object>();

            try
            {
                var datos = ObtenerDatos();

                if (!iAplicacionToken!.Validar(datos))
                {
                    respuesta["Error"] = "lbNoAutenticacion";
                    return JsonConversor.ConvertirAString(respuesta);
                }

                var entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                    JsonConversor.ConvertirAString(datos["Entidad"])
                );

                iAplicacion!.Configurar(Configuracion.ObtenerValor("StringConexion"));

                entidad = iAplicacion.Modificar(entidad);

                respuesta["Entidad"] = entidad!;
                respuesta["Respuesta"] = "OK";
                respuesta["Fecha"] = DateTime.Now.ToString();
            }
            catch (Exception ex)
            {
                respuesta["Error"] = ex.Message;
                respuesta["Respuesta"] = "Error";
            }

            return JsonConversor.ConvertirAString(respuesta);
        }

        // -------------------------------------------------------
        // BORRAR
        // -------------------------------------------------------
        [HttpPost]
        public string Borrar()
        {
            var respuesta = new Dictionary<string, object>();

            try
            {
                var datos = ObtenerDatos();

                if (!iAplicacionToken!.Validar(datos))
                {
                    respuesta["Error"] = "lbNoAutenticacion";
                    return JsonConversor.ConvertirAString(respuesta);
                }

                var entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                    JsonConversor.ConvertirAString(datos["Entidad"])
                );

                iAplicacion!.Configurar(Configuracion.ObtenerValor("StringConexion"));

                entidad = iAplicacion.Borrar(entidad);

                respuesta["Entidad"] = entidad!;
                respuesta["Respuesta"] = "OK";
                respuesta["Fecha"] = DateTime.Now.ToString();
            }
            catch (Exception ex)
            {
                respuesta["Error"] = ex.Message;
                respuesta["Respuesta"] = "Error";
            }

            return JsonConversor.ConvertirAString(respuesta);
        }
    }
}
