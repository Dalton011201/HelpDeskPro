using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDeskPro.Pages.Tickets
{
    public class DeleteModel : PageModel
    {
        private readonly TicketService _ticketService;
        public DeleteModel(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public Ticket Ticket { get; set; } = new Ticket();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var ticket = await _ticketService.GetByIdAsync(id);

            if (ticket == null)
            {
                return NotFound();
            }

            Ticket = ticket;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var ticket = await _ticketService.GetByIdAsync(id);

            if (ticket == null)
            {
                return NotFound();
            }

            await _ticketService.DeleteAsync(id);

            return RedirectToPage("Index");
        }
    }
}