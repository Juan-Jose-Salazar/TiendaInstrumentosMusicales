using lib_dominio.Entidades;

namespace lib_repositorios.Interfaces
{
    public interface IRolesAplicacion
    {
        void Configurar(string StringConexion);

        List<Roles> Listar();
    }
}
