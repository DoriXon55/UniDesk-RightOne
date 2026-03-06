using Microsoft.AspNetCore.Mvc;
using UniDesk.Web.Models;
using UniDesk.Web.Services;

namespace UniDesk.Web.Controllers
{
    public class TicketController(ITicketService ticketService) : Controller
    {
        private readonly ITicketService _ticketService = ticketService;

        public IActionResult Index(String? searchQuery)
        {
            IEnumerable<Ticket> tickets = _ticketService.GetAllTickets();

            if(!string.IsNullOrEmpty(searchQuery))
            {
                tickets = tickets.Where(s => s.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase));
            }
            return View(tickets);
        }


        public IActionResult Details(int ticketId)
        {
            var ticket = _ticketService.GetTicketById(ticketId);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        [HttpGet]
        public IActionResult CreateTicket() => View();
        

        [HttpPost]
        public IActionResult CreateTicket(Ticket newTicket)
        {
            if(!ModelState.IsValid) return View(newTicket);
            
            _ticketService.AddNewTicket(newTicket);

            return RedirectToAction(nameof(Index));
        }




    }
}
