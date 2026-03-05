using System.ComponentModel.DataAnnotations;

namespace UniDesk.Web.Models
{
    public enum Status
    {
        Utworzony,
        WTrakcieRozpatrzenia,
        Rozpatrzony,
        Zamknięty
    }

    public class Ticket
    {
        public int Id { get; set; }

        public required string Title { get; set; } = string.Empty;
        public required string Description { get; set; } = string.Empty;

        public  Status TicketStatus {get; set;}

        public  DateTime TicketCreatedAt { get; set; } = DateTime.Now;

    }


}
