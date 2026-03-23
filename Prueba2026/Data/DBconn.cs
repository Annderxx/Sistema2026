namespace Prueba2026.Data
{
    using Microsoft.EntityFrameworkCore;
    using Prueba2026.Models;

    public class DBconn : DbContext
    {
        public DBconn(DbContextOptions<DBconn> options)
        : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }

    }
}
