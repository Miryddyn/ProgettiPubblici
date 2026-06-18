using Microsoft.EntityFrameworkCore;
using ProgettoOfficina.Models;

namespace ProgettoOfficina.Context
{
    public class OfficinaContext : DbContext
    {
        public OfficinaContext(DbContextOptions<OfficinaContext> options) : base(options)
        {

        }
        public DbSet<Cliente> Clienti { get; set; }
        public DbSet<Intervento> Interventi { get; set; }
    }
}
