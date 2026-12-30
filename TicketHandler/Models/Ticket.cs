using System.ComponentModel.DataAnnotations;

namespace TicketHandler.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        public PriorityLevel? Priority { get; set; }

    }
}
