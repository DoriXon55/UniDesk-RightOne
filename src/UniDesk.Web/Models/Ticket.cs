using System.ComponentModel;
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

        [Required(ErrorMessage="Tytuł nie może być pusty.")]
        [StringLength(40, ErrorMessage = "Tytuł jest za długi.")]
        public required string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis nie może być pusty.")]
        [StringLength(255, ErrorMessage = "Tytuł jest za długi.")]
        public required string Description { get; set; } = string.Empty;

        public  Status TicketStatus {get; set;}

        public  DateTime TicketCreatedAt { get; set; } = DateTime.Now;

    }


}
