using lib_dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;


namespace lib_repositorios.Interfaces
{
    public interface IConexion
    {
        string? StringConexion { get; set; }

        DbSet<Roles> Roles { get; set; }
        DbSet<Usuarios> Usuarios { get; set; }
        DbSet<Clientes> Clientes { get; set; }
      
        DbSet<Ciudades> Ciudades { get; set; }
        DbSet<Sucursales> Sucursales { get; set; }

        DbSet<Facturas> Facturas { get; set; }
        DbSet<DetalleFactura> DetalleFactura { get; set; }

        DbSet<Categorias> Categorias { get; set; }
        DbSet<Productos> Productos { get; set; }






        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}
