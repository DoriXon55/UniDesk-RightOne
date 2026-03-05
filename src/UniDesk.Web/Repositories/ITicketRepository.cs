using UniDesk.Web.Models;

namespace UniDesk.Web.Repositories
{
    public interface ITicketRepository
    {
        IEnumerable<Ticket> GetTickets();
        Ticket GetTicketById(int ticketId);
        void InsertTicket(Ticket ticket);
        void DeleteTicket(int ticketId);
        void UpdateTicket(Ticket ticket);
    }
}
