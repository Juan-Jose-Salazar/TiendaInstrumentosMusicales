using lib_dominio.Entidades;
using lib_repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace lib_repositorios.Implementaciones
{
    public partial class Conexion : DbContext, IConexion
    {
        public string? StringConexion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.StringConexion!, p => { });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        public DbSet<Roles> Roles { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Clientes> Clientes { get; set; }
        
        public DbSet<Ciudades> Ciudades { get; set; }
        public DbSet<Sucursales> Sucursales { get; set; }
        
        public DbSet<Facturas> Facturas { get; set; }
        public DbSet<DetalleFactura> DetalleFactura { get; set; }

        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Productos> Productos { get; set; }




    }
    
}

