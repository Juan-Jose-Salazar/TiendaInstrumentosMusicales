using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;

namespace lib_presentaciones.Implementaciones
{
    public class ClientesPresentacion : IClientesPresentacion
    {
        private Comunicaciones? comunicaciones = null;

        // -----------------------------------------------------------
        // LISTAR
        // -----------------------------------------------------------
        public async Task<List<Clientes>> Listar()
        {
            var datos = new Dictionary<string, object>();

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Clientes/Listar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            var lista = JsonConversor.ConvertirAObjeto<List<Clientes>>(
                JsonConversor.ConvertirAString(respuesta["Entidades"])
            );

            return lista;
        }

        // -----------------------------------------------------------
        // GUARDAR
        // -----------------------------------------------------------
        public async Task<Clientes?> Guardar(Clientes entidad)
        {
            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Clientes/Guardar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        // -----------------------------------------------------------
        // MODIFICAR
        // -----------------------------------------------------------
        public async Task<Clientes?> Modificar(Clientes entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Clientes/Modificar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        // -----------------------------------------------------------
        // BORRAR
        // -----------------------------------------------------------
        public async Task<Clientes?> Borrar(Clientes entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Clientes/Borrar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Clientes>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }
    }
}
