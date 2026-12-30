using Microsoft.EntityFrameworkCore;
using TicketHandler.Models;

namespace TicketHandler.Data
{
    public class TicketHandlerDbContext : DbContext
    {
        public DbSet<Ticket> Tickets{ get; set; }

        public TicketHandlerDbContext(DbContextOptions<TicketHandlerDbContext> options) : base(options)
        {
        }
    }
}
