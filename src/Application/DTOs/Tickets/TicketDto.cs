using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs.EmailQueues;
using Application.DTOs.Payments;
using EventTicketAppApi.Domain.Entities;

namespace Application.DTOs.Tickets
{
    public class TicketDto
    {
        public Guid Id { get; set; }
        public DateTime PurchaseDate  { get; set; }
        public string QrCodeData { get; set; } = null!;
        public bool IsUsed { get; set; }

        public Guid UserId { get; set; }
        public Guid EventId { get; set; }

        public PaymentDto Payment { get; set; } = null!;
        public EmailQueueDto EmailQueue { get; set; } = null!;
    }
}