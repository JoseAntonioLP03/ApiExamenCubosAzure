using ApiExamenCubosAzure.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenCubosAzure.Data
{
    public class CubosContext : DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> options) : base(options)
        {
        }
        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<UsuarioCubos> UsuarioCubos { get; set; }

        public DbSet<CompraCubos> ComprasCubos { get; set; }
    }
}
