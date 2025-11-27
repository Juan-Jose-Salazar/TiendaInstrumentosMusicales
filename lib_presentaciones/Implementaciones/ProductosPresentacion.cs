using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;

namespace lib_presentaciones.Implementaciones
{
    public class ProductosPresentacion : IProductosPresentacion
    {
        private Comunicaciones? comunicaciones = null;

        // -----------------------------------------------------------
        // LISTAR
        // -----------------------------------------------------------
        public async Task<List<Productos>> Listar()
        {
            var datos = new Dictionary<string, object>();

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Productos/Listar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            var lista = JsonConversor.ConvertirAObjeto<List<Productos>>(
                JsonConversor.ConvertirAString(respuesta["Entidades"])
            );

            return lista;
        }

        // -----------------------------------------------------------
        // FILTRO
        // -----------------------------------------------------------
        public async Task<List<Productos>> Filtro(Productos entidad)
        {
            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Productos/Filtro");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            var lista = JsonConversor.ConvertirAObjeto<List<Productos>>(
                JsonConversor.ConvertirAString(respuesta["Entidades"])
            );

            return lista;
        }

        // -----------------------------------------------------------
        // GUARDAR
        // -----------------------------------------------------------
        public async Task<Productos?> Guardar(Productos entidad)
        {
            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Productos/Guardar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Productos>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        // -----------------------------------------------------------
        // MODIFICAR
        // -----------------------------------------------------------
        public async Task<Productos?> Modificar(Productos entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Productos/Modificar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Productos>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        // -----------------------------------------------------------
        // BORRAR
        // -----------------------------------------------------------
        public async Task<Productos?> Borrar(Productos entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Productos/Borrar");

            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Productos>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }
    }
}
