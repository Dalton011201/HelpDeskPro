using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDeskPro.Pages.Tickets;

public class EditModel : PageModel
{
    private readonly TicketService _ticketService;

    public EditModel(TicketService ticketService)
{
    _ticketService = ticketService;
}

[BindProperty]
public Ticket Ticket {get; set; } = new Ticket();

public async Task<IActionResult> OnGetAsync(int id)
{
    var ticket = await _ticketService.GetByIdAsync(id);

    if (ticket is null)
    {
        return NotFound();
    }

    Ticket = ticket;
    return Page();
}

public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        return Page();
    }

    var updated = await _ticketService.UpdateAsync(Ticket);

    if (!updated)
    {
        return NotFound();
    }

    return RedirectToPage("Details", new { id = Ticket.Id});
}
}