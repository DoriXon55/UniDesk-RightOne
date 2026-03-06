using Microsoft.AspNetCore.Mvc;
using UniDesk.Web.Models;
using UniDesk.Web.Services;

namespace UniDesk.Web.Controllers
{
    public class TicketController(ITicketService ticketService) : Controller
    {
        private readonly ITicketService _ticketService = ticketService;

        public IActionResult Index()
        {

            IEnumerable<Ticket> tickets = _ticketService.GetAllTickets();
            ViewData["Tickets"] = tickets;
            return View();
       
        }

        public IActionResult GetTickets()
        {
       
            
            return View();
        }




        public IActionResult Details(int ticketId)
        {
            var ticket = _ticketService.GetTicketById(ticketId);
            return View(ticket);
        }
    }
}
