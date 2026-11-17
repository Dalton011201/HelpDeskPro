using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDeskPro.Pages.Tickets;

public class IndexModel : PageModel
{
    private readonly TicketService _ticketService;

    public IndexModel(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public List<Ticket> Tickets { get; set; } = new();

    public async Task OnGetAsync()
    {
        Tickets = await _ticketService.GetAllAsync();
    }
}