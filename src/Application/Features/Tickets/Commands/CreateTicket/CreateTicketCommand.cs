using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Tickets.Commands.CreateTicket
{
    public class CreateTicketCommand
    {
        public Guid EventId { get; set; }
        public decimal PaymentAmount { get; set; }
    }
}