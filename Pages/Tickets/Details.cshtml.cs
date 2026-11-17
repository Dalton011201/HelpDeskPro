using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDeskPro.Pages.Tickets;

public class DetailsModel : PageModel
{

private readonly TicketService _ticketService;

public DetailsModel(TicketService ticketService)
{
    _ticketService = ticketService;
}

public Ticket? Ticket {get; set; }

public async Task<IActionResult> OnGetAsync(int id)
{
    Ticket = await _ticketService.GetByIdAsync(id);

    if (Ticket is null)
    {
        return NotFound();
    }

    return Page();
}
}