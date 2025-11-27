using lib_dominio.Entidades;
using lib_dominio.Nucleo;
using lib_presentaciones.Interfaces;
using Newtonsoft.Json;

namespace lib_presentaciones.Implementaciones
{
    public class FacturasPresentacion : IFacturasPresentacion
    {
        private Comunicaciones? comunicaciones = null;

        public async Task<List<Facturas>> Listar()
        {
            var lista = new List<Facturas>();
            var datos = new Dictionary<string, object>();

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Facturas/Listar");
            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            lista = JsonConversor.ConvertirAObjeto<List<Facturas>>(
                JsonConversor.ConvertirAString(respuesta["Entidades"])
            );

            return lista;
        }

        public async Task<Facturas?> Guardar(Facturas? entidad)
        {
            if (entidad == null || entidad.Id != 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Facturas/Guardar");
            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Facturas>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        public async Task<Facturas?> Modificar(Facturas? entidad)
        {
            if (entidad == null || entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Facturas/Modificar");
            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Facturas>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        public async Task<Facturas?> Borrar(Facturas? entidad)
        {
            if (entidad == null || entidad.Id == 0)
                throw new Exception("lbFaltaInformacion");

            var datos = new Dictionary<string, object>();
            datos["Entidad"] = entidad;

            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Facturas/Borrar");
            var respuesta = await comunicaciones.Ejecutar(datos);

            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString());

            entidad = JsonConversor.ConvertirAObjeto<Facturas>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return entidad;
        }

        public async Task<Facturas?> GuardarFacturaConDetalles(Facturas factura, List<DetalleFactura> detalles)
        {
            var dto = new FacturaDTO
            {
                Factura = factura,
                Detalles = detalles
            };

            var datos = new Dictionary<string, object>();
            datos["Factura"] = dto.Factura;
            datos["Detalles"] = dto.Detalles;


            comunicaciones = new Comunicaciones();
            datos = comunicaciones.ConstruirUrl(datos, "Facturas/Guardar");
            var respuesta = await comunicaciones.Ejecutar(datos);

            Console.WriteLine("RESPUESTA DEL API:");
            Console.WriteLine(JsonConvert.SerializeObject(respuesta));


            if (respuesta.ContainsKey("Error"))
                throw new Exception(respuesta["Error"].ToString()!);

            var fact = JsonConversor.ConvertirAObjeto<Facturas>(
                JsonConversor.ConvertirAString(respuesta["Entidad"])
            );

            return fact;
        }

        public class FacturaDTO
        {
            public Facturas Factura { get; set; }
            public List<DetalleFactura> Detalles { get; set; }
        }


    }
}
