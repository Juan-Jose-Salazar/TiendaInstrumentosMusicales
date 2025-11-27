using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;

namespace lib_presentaciones.Implementaciones
{
    public class RolesPresentacion : IRolesPresentacion
    {
        private Comunicaciones? comunicaciones = null;

        public async Task<List<Roles>> Listar()
        {
            var lista = new List<Roles>();
            var datos = new Dictionary<string, object>();

            comunicaciones = new Comunicaciones();

            // Construir URL → Roles/Listar
            datos = comunicaciones.ConstruirUrl(datos, "Roles/Listar");

            // Ejecutar llamada al backend
            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString()!);

            // Convertir resultado en lista de Roles
            lista = JsonConversor.ConvertirAObjeto<List<Roles>>(
                JsonConversor.ConvertirAString(respuesta["Entidades"])
            );

            return lista;
        }
    }
}
