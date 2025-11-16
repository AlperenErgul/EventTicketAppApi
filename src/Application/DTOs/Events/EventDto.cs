using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.DTOs.Events
{
    public class EventDto
    {
         public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int TicketSold { get; set; }

        public Guid OrganizerId { get; set; }
        public string OrganizerFullName { get; set; } = string.Empty;

        public string RowVersion { get; set; } = string.Empty;
    }
}