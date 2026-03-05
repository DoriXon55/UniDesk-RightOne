using System.Collections.Generic;
using UniDesk.Web.Models;

namespace UniDesk.Web.Services
{
    public interface ITicketService
    {
        IEnumerable<Ticket> GetAllTickets();
        Ticket? GetTicketById (int ticketId);
        void AddNewTicket(Ticket ticket);
    }
}
