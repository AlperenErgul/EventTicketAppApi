using System;
using Application.Common.Responses;
using EventTicketAppApi.Domain.Entities;
using MediatR;

namespace Application.Features.Events.Queries.GetEventById
{
    public class GetEventByIdQuery : IRequest<ApiResponse<Event>>
    {
        public Guid Id { get; set; }
    }
}