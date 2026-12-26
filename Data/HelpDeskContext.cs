using HelpDeskPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace HelpDeskPro.Data;

public class HelpDeskContext : IdentityDbContext
{
    public HelpDeskContext(DbContextOptions<HelpDeskContext> options)
    : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
}