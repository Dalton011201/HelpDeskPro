using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Services;

public class TicketService
{
    private readonly HelpDeskContext _context;

    public TicketService(HelpDeskContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
             .OrderByDescending(t => t.CreatedAt)
             .ToListAsync();
    }
    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FindAsync(id);
    }

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }
    
    public async Task<bool> UpdateAsync(Ticket ticket)
    {
        var existingTicket = await _context.Tickets.FindAsync(ticket.Id);

        if (existingTicket is null)
        {
            return false;
        }

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Category = ticket.Category;
        existingTicket.Priority = ticket.Priority;
        existingTicket.Status = ticket.Status;
        existingTicket.AssignedTechnician = ticket.AssignedTechnician;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket is null)
        {
            return false;
        }

        _context.Tickets.Remove(ticket);

        await _context.SaveChangesAsync();

        return true;
    }
}