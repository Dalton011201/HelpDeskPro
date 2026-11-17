using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDeskPro.Pages.Tickets;

public class CreateModel : PageModel
{
    private readonly TicketService _ticketService;

    public CreateModel(TicketService ticketService)
    {
        _ticketService = ticketService;
    }
    [BindProperty]
    public Ticket Ticket { get; set; } = new Ticket();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _ticketService.CreateAsync(Ticket);

        return RedirectToPage("Index");
    }
}
