using HelpDeskPro.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Data;

public class HelpDeskContext : DbContext
{
    public HelpDeskContext(DbContextOptions<HelpDeskContext> options)
    : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
}