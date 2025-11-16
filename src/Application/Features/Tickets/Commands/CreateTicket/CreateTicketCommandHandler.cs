using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Responses;
using Application.DTOs.Tickets;
using Application.Exceptions;
using Application.Interfaces.Services;
using AutoMapper;
using EventTicketAppApi.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tickets.Commands.CreateTicket
{
    public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, ApiResponse<TicketDto>>
    {

        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUserContext _userContext;


        public CreateTicketCommandHandler(IApplicationDbContext context, IMapper mapper, IUserContext userContext)
        {
            _context = context;
            _mapper = mapper;
            _userContext = userContext;
        }

        public async Task<ApiResponse<TicketDto>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            var currentUser = _userContext.GetCurrentUser();


            if (currentUser == null)
            {
                throw new UnauthorizedException("User not authenticated");
            }

            var userId = currentUser.Id;

            var ev = await _context.Events
                .FirstOrDefaultAsync(x => x.Id == request.EventId, cancellationToken);

            if (ev == null)
            {
                throw new NotFoundException("Event not found");
            }

            var ticket = new Ticket
            {
                EventId = request.EventId,
                UserId = userId,
                QrCodeData = Guid.NewGuid().ToString()
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync(cancellationToken);

            var payment = new Payment
            {
                TicketId = ticket.Id,
                UserId = userId,
                Amount = request.PaymentAmount,
                PaymentReference = Guid.NewGuid().ToString()
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync(cancellationToken);
            
            var email = new EmailQueue
            {
                TicketId = ticket.Id,
                ToEmail = currentUser.Email,
                Subject = "Your Ticket",
                Body = "Here is your QR code"
            };

            _context.EmailQueues.Add(email);
            await _context.SaveChangesAsync(cancellationToken);

            ticket.Payment = payment;
            ticket.EmailQueue = email;

            return _mapper.Map<TicketDto>(ticket);
        }
    }
}