using AspNetCoreGeneratedDocument;
using UniDesk.Web.Models;
using UniDesk.Web.Repositories;

namespace UniDesk.Web.Services
{
    public class TicketService : ITicketService
    {

        private readonly List<Ticket> _tickets;

        public TicketService()
        {
            _tickets = [
            new Ticket
            {
                Id = 1,
                Title = "Nagła sprawa",
                Description = "Gdybym miał powiedzieć, co w życiu cenie najbardziej, powiedziałbym, że ludzi.",
                TicketStatus = Status.WTrakcieRozpatrzenia,
                TicketCreatedAt = DateTime.Now
            },
            new Ticket
            {
                Id = 2,
                Title = "Zabójczo Nagła sprawa",
                Description = "Gdybym miał powiedzieć, co w życiu cenie najbardziej, powiedziałbym, że pieski.",
                TicketStatus = Status.Rozpatrzony,
                TicketCreatedAt = DateTime.Now
            }
            ];
        }

        public void AddNewTicket(Ticket ticket)
        {
            ticket.Id = _tickets.Count != 0 ? _tickets.Max(t => t.Id) + 1 : 1;
            _tickets.Add(ticket);
        }

        public IEnumerable<Ticket> GetAllTickets()
        {
            return _tickets;
        }

        public Ticket? GetTicketById(int ticketId)
        {
            var ticket = _tickets.Find(t => t.Id == ticketId);

            Console.WriteLine(ticket);

            if (ticket != null)
            {
                return ticket;
            } else
            {
                return null;
            }
        
        }
    }
}
