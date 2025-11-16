using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs.EmailQueues;
using Application.DTOs.Payments;
using Application.DTOs.Tickets;
using AutoMapper;
using EventTicketAppApi.Domain.Entities;

namespace Application.Common.Mappings
{
    public class TicketMapping : Profile
    {
        public TicketMapping()
        {
            CreateMap<Ticket, TicketDto>();
            CreateMap<Payment, PaymentDto>();
            CreateMap<EmailQueue, EmailQueueDto>();
        }
    }
}